using System;
using System.Collections.Generic;
using System.Linq;

namespace Hiring
{
    public class Item
    {
        public string prompt, passage, explanation, response, diagram;
        public string[] options;
        public int answer = -1, key = -1, dimension;
        public bool reverse;
        public double reaction;
        public bool Answered => answer >= 0 || !string.IsNullOrEmpty(response);
    }

    public class Round
    {
        public int id, difficulty, count, seconds, index, interval, cursor;
        public double elapsed, wordStart;
        public List<Item> items = new List<Item>();
        public int[] digits, entered, right;
        public bool Speed => id == 5 || id == 6;
        public int Period => seconds / count;
        public int Answered => Speed ? entered.Sum() : items.Count(q => q.Answered);
        public int Correct => Speed ? right.Sum() : items.Count(q => q.key >= 0 && q.key == q.answer);
        public int Total => Speed ? Answered : count;
        public bool Done => elapsed >= seconds || (id == 7 && index >= count);
        public double Remaining => id == 7 ? Period - (elapsed-wordStart) :
            Speed ? (interval+1)*Period - elapsed : seconds - elapsed;
        public int Offset => id == 5 ? interval*36 + 35-cursor : cursor;
        public int Step => id == 5 ? -1 : 1;
        public int IntervalsUsed => Math.Min(count,interval+1);
        public double Mean => entered.Take(IntervalsUsed).Average();
        public double Deviation
        {
            get {
                double average=Mean;
                return Math.Sqrt(entered.Take(IntervalsUsed).Average(x=>(x-average)*(x-average)));
            }
        }

        public void Tick(double delta)
        {
            if (Done) return;
            elapsed = Math.Min(seconds, elapsed + delta);
            if (id == 7)
                while (index < count && elapsed >= wordStart + Period)
                {
                    items[index++].reaction = Period;
                    wordStart += Period;
                }
            if (!Speed) return;
            int n = Math.Min(count-1,(int)elapsed / Period);
            if (n != interval && id == 5) cursor = 0;
            interval = n;
        }

        public void Associate(string text)
        {
            if (Done || id != 7) return;
            Item q = items[index++];
            q.response = text;
            q.reaction = elapsed - wordStart;
            wordStart = elapsed;
        }

        public void Digit(int value)
        {
            if (!Speed || Done || (id == 5 && cursor == 35) || cursor >= digits.Length-1) return;
            entered[interval]++;
            if (value == (digits[Offset] + digits[Offset+Step]) % 10) right[interval]++;
            cursor++;
        }

        public double Trait(int dimension)
        {
            var answered = items.Where(q => q.dimension == dimension && q.Answered);
            return answered.Select(q => q.reverse ? 5-q.answer : q.answer+1).DefaultIfEmpty().Average();
        }
    }

    public class Practice
    {
        public static readonly int[,] Counts = {
            {10,12,15},{10,12,15},{6,10,10},{10,12,15},{8,10,12},
            {8,10,12},{4,5,6},{16,24,24},{25,25,25}
        };
        public static readonly int[,] Seconds = {
            {900,1080,1080},{720,900,900},{600,720,540},{480,480,480},{720,840,840},
            {160,200,180},{120,150,180},{144,168,120},{600,480,360}
        };
        public static readonly string[] Names = {
            "Logic|Logika","Basic maths|Matematika dasar","Reading|Penalaran bahasa",
            "Verbal analogies|Analogi verbal","Spatial reasoning|Spasial",
            "Kraepelin","Pauli","Word association|Asosiasi kata","Big Five"
        };
        public static readonly string[] Traits = {
            "Conscientiousness|Ketelitian","Emotional stability|Stabilitas emosi",
            "Extraversion|Ekstraversi","Agreeableness|Kerja sama","Openness|Keterbukaan"
        };
        public readonly bool indonesian;
        public readonly int level;
        readonly Random rng;
        readonly string[][] bank, verbal;
        public string L(string pair) => indonesian && pair.Contains("|") ?
            pair.Substring(pair.IndexOf('|') + 1) : pair.Split('|')[0];
        public string Name(int id) => L(Names[id]);
        public string LevelName(int difficulty) => L(new[]{"Easy|Mudah","Medium|Sedang","Hard|Sulit"}[difficulty]);
        public string Level => LevelName(level);
        public Practice(bool id, int difficulty, string source, string english, int seed)
        {
            indonesian = id;
            level = difficulty;
            rng = new Random(seed);
            bank = Parse(source);
            verbal = id ? bank : Parse(english);
        }

        static string[][] Parse(string s) => s.Split(new[]{'\n','\r'},StringSplitOptions.RemoveEmptyEntries)
            .Select(x=>x.Split('|')).ToArray();
        T[] Mix<T>(IEnumerable<T> a) => a.OrderBy(x=>rng.Next()).ToArray();

        public List<int> Shuffle()
        {
            var pack = Mix(Enumerable.Range(0,5)).Take(2).ToList();
            pack.Add(rng.Next(5,7));
            pack.Add(Mix(new[]{7,4,3,1,0}.Except(pack))[0]);
            return Mix(pack).ToList();
        }

        // Story uses the same balanced pack but deals all three levels and a wildcard.
        public List<Round> StoryExam()
        {
            var levels=Mix(new[]{0,1,2,rng.Next(3)});
            return Shuffle().Select((id,i)=>new Practice(this,levels[i]).Create(id)).ToList();
        }

        Practice(Practice parent,int difficulty)
        {
            indonesian=parent.indonesian;
            level=difficulty;
            bank=parent.bank;
            verbal=parent.verbal;
            rng=parent.rng;
        }

        public Round Create(int id)
        {
            var r = new Round { id=id, difficulty=level, count=Counts[id,level], seconds=Seconds[id,level] };
            int n = r.count;
            if (r.Speed)
            {
                r.digits = Enumerable.Range(0, id==5 ? 36*n : 30*r.seconds+8).Select(i=>rng.Next(1,10)).ToArray();
                r.entered = new int[n];
                r.right = new int[n];
            }
            else if (id == 7)
            {
                var groups = new List<string[][]>();
                for(int i=0;i<4;i++)
                {
                    var group = bank.Where(s=>s[0]=="W"+i);
                    groups.Add(Mix(Mix(group.Take(8)).Take(n==16 ? 3 : 4)
                        .Concat(Mix(group.Skip(8)).Take(n==16 ? 1 : 2))));
                }
                for(int i=0;i<n;i++) r.items.Add(new Item{ prompt=groups[i%4][i/4][indonesian?2:1] });
            }
            else if (id == 8)
            {
                foreach (var row in bank.Where(x=>x[0].StartsWith("B")))
                    r.items.Add(new Item { prompt=row[indonesian?2:1], dimension=r.items.Count%5,
                        reverse=row[0]=="B-", options=L("Strongly disagree,Disagree,Neutral,Agree,Strongly agree|Sangat tidak setuju,Tidak setuju,Netral,Setuju,Sangat setuju").Split(',') });
            }
            else if (id == 2)
            {
                foreach(int k in new[]{rng.Next(3),rng.Next(3,5),rng.Next(5,7)}.Take(level==0?2:3))
                {
                    string passage = verbal.Single(x=>x[0]=="P"+k)[1];
                    foreach(var row in verbal.Where(x=>x[0]=="R"+k))
                        r.items.Add(Choice(row[1],row[6],row.Skip(2).Take(4),passage));
                }
            }
            else if (id == 3)
            {
                foreach(var row in Mix(verbal.Where(x=>x[0]=="A"+level)).Take(n))
                    r.items.Add(Choice(row[1],row[6],row.Skip(2).Take(4)));
            }
            else
            {
                var prompts = new HashSet<string>();
                for(int i=0;i<n;i++)
                {
                    Item q;
                    do { q = id==0 ? Logic(i) : id==1 ? Maths(i) : Spatial(i); }
                    while (!prompts.Add(q.prompt+q.diagram));
                    r.items.Add(q);
                }
                r.items = Mix(r.items).ToList();
            }
            return r;
        }

        Item Choice(string prompt,string why,IEnumerable<string> values,string passage=null,string diagram=null)
        {
            string[] opts = Mix(values);
            return new Item{prompt=prompt, options=opts,key=Array.IndexOf(opts,values.First()),
                explanation=why,passage=passage,diagram=diagram};
        }

        Item Number(string prompt,int result,string why)
        {
            var choices = new List<int>{result};
            int spread=Math.Max(4,Math.Abs(result)/6);
            while(choices.Count<4)
            {
                int offset=rng.Next(1,spread+1)*(rng.Next(2)==0?-1:1);
                if(!choices.Contains(result+offset)) choices.Add(result+offset);
            }
            return Choice(prompt,why,choices.Select(x=>x.ToString()));
        }

        Item Logic(int i)
        {
            int a=rng.Next(2,20), b=rng.Next(2,9);
            if(i==5 || i==10)
            {
                int step=level+1;
                int start=rng.Next(26);
                string Letter(int k)=>((char)('A'+(start+step*k+(i==10?k*(k-1)/2:0))%26)).ToString();
                var alphabet=Enumerable.Range(0,26).Select(k=>((char)('A'+k)).ToString());
                return Choice(string.Join("    /    ",Enumerable.Range(0,5).Select(Letter))+"    /    ?    (Z → A)",
                    i==5?L($"Advance {step} letter(s) each time.|Maju {step} huruf setiap langkah."):
                    L($"Start with a step of {step} and increase it by one each time.|Mulai dengan langkah {step} huruf dan tambah satu tiap langkah."),
                    new[]{Letter(5)}.Concat(Mix(alphabet.Where(x=>x!=Letter(5))).Take(3)));
            }
            if(i%5==1)
            {
                string[] people=Mix(new[]{"Dewi","Ira","Sam","Ayu","Budi","Joko","Maya","Adi"});
                string x=people[0],y=people[1],z=people[2],w=people[3];
                string clues=L($"{x} arrives before {y}. {z} arrives before {x}.|{x} tiba sebelum {y}. {z} tiba sebelum {x}.");
                if(level==0) return Choice(clues+L(" Who arrives first?| Siapa yang tiba pertama?"),
                    $"{z} > {x} > {y}", new[]{z,x,y,L("Unknown|Tidak diketahui")});
                return Choice(clues+L($" {w} arrives after {y}. Who arrives { (level==1?"second":"third") }?| {w} tiba setelah {y}. Siapa yang tiba {(level==1?"kedua":"ketiga")}?"),
                    $"{z} > {x} > {y} > {w}",new[]{level==1?x:y,z,level==1?y:x,w});
            }
            if(i%5==3)
            {
                string team=((char)('A'+rng.Next(26))).ToString();
                string name=Mix(new[]{"Rina","Nia","Adi","Dodi"})[0];
                bool inverse=i==8;
                if(i==13)
                    return Choice(L($"Every auditor belongs to team {team}. No member of {team} handles cash. {name} handles cash. What follows?|Semua auditor anggota tim {team}. Tidak ada anggota tim {team} yang menangani uang tunai. {name} menangani uang tunai. Apa simpulannya?"),
                        L($"Handling cash excludes {name} from team {team}, which includes every auditor.|Karena menangani uang tunai, {name} bukan anggota tim {team} yang mencakup semua auditor."),
                        new[]{L($"{name} cannot be an auditor.|{name} bukan auditor."),L($"{name} is an auditor.|{name} adalah auditor."),L($"{name} belongs to {team}.|{name} anggota tim {team}."),L("No one handles cash.|Tidak ada yang menangani uang tunai.")});
                string fact=L($"All members of team {team} have a badge. |Semua anggota tim {team} punya lencana. ");
                if(level==2) fact+=L("Only badge holders may enter the vault. |Hanya pemilik lencana yang boleh masuk brankas. ");
                string clue=inverse ? L($"{name} has a badge. |{name} punya lencana. "):
                    L($"{name} has no badge. |{name} tidak punya lencana. ");
                string no=L("Definitely not|Pasti bukan"), maybe=L("Cannot tell|Tidak bisa dipastikan");
                return Choice(fact+clue+L($"Is {name} on team {team}?|Apakah {name} anggota tim {team}?"),
                    inverse?L("Other teams may also have badges.|Tim lain juga bisa punya lencana."):
                    L("Membership requires a badge.|Setiap anggota wajib punya lencana."),
                    new[]{inverse?maybe:no,inverse?no:maybe,L("Definitely yes|Pasti anggota"),L("The facts conflict|Faktanya bertentangan")});
            }
            int mode=(i%5==0?0:i%5==2?1:2)+level;
            var seq=new List<int>{a};
            for(int k=1;k<=5;k++){
                int v=seq.Last();
                seq.Add(mode==0?v+b:mode==1?v*2:mode==2?v+b+k-1:mode==3?v*2+b:v+(k%2==1?b:-1));
            }
            string rule=new[]{L($"Add {b}.|Tambah {b}."),L("Double each term.|Kalikan dua."),
                L($"Add {b}, then {b+1}, and increase the step by one each time.|Tambah {b}, lalu {b+1}, dan naikkan selisih satu tiap langkah."),
                L($"Double, then add {b}.|Kalikan dua, lalu tambah {b}."),L($"Alternate +{b} and -1.|Bergantian +{b} dan -1.")}[mode];
            return Number(string.Join("    /    ",seq.Take(5))+"    /    ?",seq.Last(),rule);
        }

        Item Maths(int i)
        {
            int a=rng.Next(3,16)+level*8,b=rng.Next(2,9),c=rng.Next(2,8)+level*3;
            int price=a*20,p=b*5, extra=level==2?10:0;
            if(i==5 || i==10)
                return Number($"({b}/{b+c} + {c}/{b+c}) × {a} + {extra} = ?",a+extra,
                    $"({b} + {c}) / {b+c} = 1.   1 × {a} + {extra} = {a+extra}");
            if(i==6 && level>0)
                return Number(L($"An invoice for Rp {price*10} is discounted by {p}%, then by another 10%. Find the final total in rupiah.|Tagihan Rp {price*10} mendapat diskon {p}%, lalu diskon lagi 10%. Berapa total akhirnya dalam rupiah?"),
                    (price-a*b)*9,$"{price*10} × (100 - {p}) / 100 × 90 / 100 = {(price-a*b)*9}");
            if(i==13)
                return Number(L($"{b} clerks process a backlog in {a*c} hours. At equal, constant rates, how many hours would {c} clerks need?|{b} petugas menyelesaikan arsip dalam {a*c} jam. Dengan laju tetap dan sama, berapa jam yang diperlukan {c} petugas?"),
                    a*b,$"{b} × {a*c} / {c} = {a*b}");
            switch(i%5)
            {
                case 0: return Number($"{a} + {b} × {c} - {extra} = ?",a+b*c-extra,
                    L($"Multiply first. {b} × {c} = {b*c}.|Kalikan dulu. {b} × {c} = {b*c}."));
                case 1: return Number(L($"A chair costs Rp {price}. After a {p}% discount, what is the price in rupiah?|Harga kursi Rp {price}. Setelah diskon {p}%, berapa harganya dalam rupiah?"),
                    price-a*b,$"{price} × (100 - {p}) / 100 = {price-a*b}");
                case 2: return Number($"{b}x + {a} = {b*c+a}.    x = ?",c,$"x = ({b*c+a} - {a}) / {b}");
                case 3: return Number(L($"A printer makes {a*b} copies in {b} minutes. At this rate, how many in {c+8} minutes?|Mesin mencetak {a*b} lembar dalam {b} menit. Dengan laju tetap, berapa lembar dalam {c+8} menit?"),
                    a*(c+8),$"{a*b} / {b} × {c+8} = {a*(c+8)}");
                default: return Number(L($"Red and blue files are in the ratio {b} : {c}. There are {(b+c)*a} files. How many are blue?|Rasio map merah dan biru adalah {b} : {c}. Totalnya {(b+c)*a} map. Berapa map biru?"),
                    c*a,$"{(b+c)*a} × {c} / ({b}+{c}) = {c*a}");
            }
        }

        Item Spatial(int i)
        {
            if(i%3==0)
            {
                string faces=new string(Mix("ABCDEF"));
                int at=level==0?1:rng.Next(6), opposite=new[]{2,3,0,1,5,4}[at];
                return Choice(L($"Fold the cube. Which face is opposite {faces[at]}?|Lipat kubus. Sisi mana yang berlawanan dengan {faces[at]}?"),
                    L("Opposite pairs|Pasangan berlawanan")+$"   {faces[0]}-{faces[2]}   {faces[1]}-{faces[3]}   {faces[4]}-{faces[5]}",
                    new[]{faces[opposite]}.Concat(Mix(faces.Where((x,k)=>k!=at && k!=opposite)).Take(3)).Select(x=>x.ToString()),null,"C"+faces);
            }
            if(i%3==1)
            {
                int start=rng.Next(8), step=level+1;
                if(level==2 && rng.Next(2)==0) step=-step;
                int Pos(int k)=>(start+32+k*step)%8;
                return Choice(L("Which grid comes next?|Pola berikutnya yang mana?"),
                    L($"Move {Math.Abs(step)} places {(step>0?"clockwise":"counterclockwise")} around the edge.|Geser {Math.Abs(step)} langkah {(step>0?"searah":"berlawanan arah")} jarum jam di tepi."),
                    new[]{0,1,3,6}.Select(k=>"G"+((Pos(3)+k)%8)), null,$"G{Pos(0)}{Pos(1)}{Pos(2)}");
            }
            int turn=level+1;
            string shape=new[]{"110010010","100111010","011110001","101111100","111010100"}[rng.Next(5)];
            string[] variants=new string[4];
            for(int k=0;k<4;k++)
            {
                variants[k]="T"+shape;
                shape=new string(new[]{6,3,0,7,4,1,8,5,2}.Select(j=>shape[j]).ToArray());
            }
            return Choice(L($"Rotate this shape {turn*90}° clockwise.|Putar bentuk ini {turn*90}° searah jarum jam."),
                L($"Turn right by 90° {new[]{"once","twice","three times"}[turn-1]}.|Putar seperempat lingkaran ke kanan sebanyak {turn} kali."),
                new[]{variants[turn]}.Concat(variants.Where((v,k)=>k!=turn)),null,variants[0]);
        }
    }
}

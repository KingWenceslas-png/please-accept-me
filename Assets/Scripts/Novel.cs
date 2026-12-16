using System;
using System.Collections.Generic;
using System.Linq;

namespace Hiring
{
    public enum Place { Bed, Mail, Wardrobe, Lobby, PrintShop, Hall, Washroom, Corridor, Door, Interview }
    public enum Beat
    {
        Profile, Wake, Envelope, Invitation, Dress, Lobby, Forgot, Request, Copy, Broken, Details, Proof, Printed,
        Lift, Panic, Run, Breathe, Recovered, Hello, Reassure, Introduce, Clothes, Resume, Vacancy, Ask, Advice,
        TestTip, Door, Knock, Seat, Background, Pitch, Response, Problem, Feedback, Exam, Verdict, Farewell, Outside,
        Tell, Reply, End
    }

    // A run lives only in memory. User text is inserted after language selection.
    public sealed partial class Novel
    {
        public readonly bool bahasa;
        public string name="";
        public int gender=-1, outfit=-1, field;
        public readonly string[] cv=new string[6];
        public Beat beat {get;private set;} = Beat.Profile;
        public int greeting, topic, motivation, solution, feeling;
        public int correct, total, speedCorrect, speedTotal;
        public string weak;
        public readonly Breathing breath=new Breathing();
        public Novel(bool id){bahasa=id;}
        public string T(string en,string id)=>bahasa?id:en;
        public string L(string pair)=>pair.Contains("|")?pair.Split('|')[bahasa?1:0]:pair;

        public string[] Genders=>new[]{L("Woman|Perempuan"),L("Man|Laki-laki"),L("Non-binary|Nonbiner")};
        public string[] Outfits=>new[]{L("Midnight suit|Setelan biru tua"),L("Sunflower cardigan|Kardigan kuning"),L("Chilli shirt|Kemeja cabai")};
        public string Restroom=>new[]{L("Women’s room|Toilet wanita"),L("Men’s room|Toilet pria"),L("All-gender restroom|Toilet universal")}[gender];
        public string[] Fields=>new[]{
            L("Education|Pendidikan"),L("Experience|Pengalaman"),L("Last company or group|Perusahaan atau organisasi terakhir"),
            L("Key skill|Keterampilan utama"),L("Proudest project|Proyek kebanggaan"),L("Hobby|Hobi")
        };
        public string[] Examples=>new[]{
            L("Accounting diploma|D3 Akuntansi"),L("Six months as a cashier|Kasir selama enam bulan"),
            L("Moon Mart|Toko Bulan"),L("Checking invoices|Memeriksa faktur"),
            L("A stock tracker|Pencatat stok barang"),L("Collecting odd receipts|Mengoleksi struk unik")
        };
        public string[] FirstJob=>new[]{
            L("High school|SMA"),L("First job application|Baru pertama melamar"),
            L("School cooperative|Koperasi sekolah"),L("Organizing files|Menata arsip"),
            L("A charity book sale|Bazar buku amal"),L("Drawing comics|Menggambar komik")
        };

        public Place Location
        {
            get {
                if(beat<=Beat.Wake)return Place.Bed;
                if(beat<=Beat.Invitation)return Place.Mail;
                if(beat==Beat.Dress)return Place.Wardrobe;
                if(beat<=Beat.Forgot)return Place.Lobby;
                if(beat<=Beat.Printed)return Place.PrintShop;
                if(beat<=Beat.Run)return Place.Hall;
                if(beat<=Beat.Recovered)return Place.Washroom;
                if(beat<=Beat.TestTip || beat>=Beat.Outside)return Place.Corridor;
                if(beat<=Beat.Knock)return Place.Door;
                return Place.Interview;
            }
        }
        public string Caption
        {
            get {
                switch(Location){
                    case Place.Bed: case Place.Mail: case Place.Wardrobe:return L("06:40   /   My apartment|06.40   /   Apartemenku");
                    case Place.Lobby:return L("08:17   /   Grim & Co. lobby|08.17   /   Lobi Grim & Co.");
                    case Place.PrintShop:return L("08:24   /   Copy Cat Print|08.24   /   Fotokopi Copy Cat");
                    case Place.Hall:return L("08:47   /   Floor 7|08.47   /   Lantai 7");
                    case Place.Washroom:return "07   /   "+Restroom;
                    case Place.Door:return L("08:59   /   Office 704|08.59   /   Ruang 704");
                    case Place.Interview:return L("704   /   Personnel|704   /   Personalia");
                    default:return L("07   /   Outside HR|07   /   Lorong personalia");
                }
            }
        }
        public string Guntur=>L("Mr. Guntur|Pak Guntur");
        public string Speaker
        {
            get {
                if(beat>=Beat.Copy && beat<=Beat.Printed)return L("Beni   /   Copy Cat|Beni   /   Copy Cat");
                if(beat>=Beat.Hello && beat<=Beat.TestTip || beat==Beat.Outside || beat==Beat.Reply)return L("Nara   /   Junior HR|Nara   /   Staf HR");
                if(beat>=Beat.Knock && beat<=Beat.Farewell && beat!=Beat.Pitch)return Guntur;
                return name;
            }
        }
        public bool Ready=>!string.IsNullOrWhiteSpace(name) && gender>=0 && gender<3;
        public bool Complete=>cv.All(s=>!string.IsNullOrWhiteSpace(s));
        public void Step(int choice=0)
        {
            switch(beat)
            {
                case Beat.Profile:
                    if(!Ready)return;
                    name=name.Trim();break;
                case Beat.Dress: outfit=choice;break;
                case Beat.Details:
                    if(string.IsNullOrWhiteSpace(cv[field]))return;
                    cv[field]=cv[field].Trim();
                    if(field<5){field++;return;}
                    break;
                case Beat.Proof:
                    if(choice==1){field=0;beat=Beat.Details;return;}
                    if(!Complete)return;
                    break;
                case Beat.Hello:greeting=choice;break;
                case Beat.Ask:topic=choice;break;
                case Beat.Background:motivation=choice;break;
                case Beat.Problem:solution=choice;break;
                case Beat.Tell:feeling=choice;break;
                case Beat.Exam:case Beat.End:return;
            }
            beat++;
        }
        public void Score(Practice test,List<Round> rounds)
        {
            var reasoning=rounds.Where(r=>r.id<5).ToArray();
            total=reasoning.Sum(r=>r.count);
            correct=reasoning.Sum(r=>r.Correct);
            weak=test.Name(reasoning.OrderBy(r=>(double)r.Correct/r.count).First().id);
            var speed=rounds.Single(r=>r.Speed);
            speedCorrect=speed.Correct;speedTotal=speed.Answered;
            beat=Beat.Verdict;
        }
        public string TimeAdvice=>L("For Pauli, go down. For Kraepelin, go up and start fresh at the bell. If you see 8 and 7, just type 5. Save the other digit for retirement.|Pauli ke bawah. Kraepelin ke atas, ganti kolom saat bel. Kalau ketemu 8 dan 7, ketik 5 saja. Simpan angka satunya buat pensiun.");
    }

    // Player input drives the animation. Changing direction early only pauses it.
    public sealed class Breathing
    {
        public int cycles {get;private set;}
        public bool expanding {get;private set;}=true;
        public float fill {get;private set;}
        public bool Done=>cycles==3;
        public void Tick(bool held,float dt)
        {
            if(Done || held!=expanding)return;
            if(expanding){
                fill=Math.Min(1,fill+dt/2.4f);
                if(fill>=1)expanding=false;
            }else{
                fill=Math.Max(0,fill-dt/3f);
                if(fill<=0){cycles++;expanding=true;}
            }
        }
    }
}

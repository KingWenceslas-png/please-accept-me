using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Hiring
{
    public static class Report
    {
        public static string Summary(Practice t,List<Round> rounds)
        {
            var scored=rounds.Where(r=>r.id<5);
            int total=scored.Sum(r=>r.count), correct=scored.Sum(r=>r.Correct);
            if(total==0)return t.Level;
            return t.L("Cognitive|Kognitif")+$"   {correct} / {total}   ({100.0*correct/total:0}%)";
        }

        public static string Pace(Practice t,Round r)
        {
            string pace=t.L("Mean|Rerata")+$" {r.Mean:0.0}   /   SD {r.Deviation:0.0}";
            if(r.id==6 && r.IntervalsUsed>=2)
                pace+=t.L("   /   First to last|   /   Awal ke akhir")+$"   {r.entered[0]} -> {r.entered[r.IntervalsUsed-1]}";
            return pace;
        }
        public static string Score(Practice t, Round r)
        {
            if(r.id>=7) return $"{r.Answered} / {r.count} "+t.L("responses|respons");
            if(r.Total==0) return t.L("No entries|Belum diisi");
            string score=$"{r.Correct} / {r.Total}  ({100.0*r.Correct/r.Total:0}%)";
            return score+"  "+t.L("correct|benar");
        }
        public static string Save(string folder,Practice t,string alias,List<Round> rounds)
        {
            string L(string value)=>t.L(value);
            var lines=new List<string>();
            void Add(string s)
            {
                s=s.Replace('–','-').Replace('—','-').Replace('’','\'').Replace('“','"').Replace('”','"')
                    .Replace("×","x").Replace("°"," deg").Replace("↔"," <-> ").Replace("→"," -> ");
                while(s.Length>86)
                {
                    int cut=s.LastIndexOf(' ',86);
                    if(cut<1)cut=86;
                    lines.Add(s.Substring(0,cut));
                    s=s.Substring(cut).TrimStart();
                }
                lines.Add(s);
            }
            var now=DateTime.Now;
            string mode=rounds.Any(r=>r.difficulty!=t.level)?L("Story / Mixed|Cerita / Campuran"):t.Level;
            Add($"{now:yyyy-MM-dd HH:mm}   /   {mode}   /   {alias}");
            Add(L("Practice only. This is not a hiring decision or a diagnosis.|Hanya untuk latihan. Bukan keputusan rekrutmen atau diagnosis."));
            Add(Summary(t,rounds));
            foreach(var r in rounds) Add(t.Name(r.id)+"    "+Score(t,r));
            foreach(var r in rounds)
            {
                Add("");
                Add("----- "+t.Name(r.id).ToUpperInvariant()+" / "+t.LevelName(r.difficulty)+$"    {r.elapsed:0} / {r.seconds} s -----");
                Add(Score(t,r));
                if(r.Speed)
                {
                    int periods=r.IntervalsUsed;
                    Add(L("Entries per interval, including the last partial interval|Entri per interval termasuk interval parsial terakhir"));
                    Add(Pace(t,r));
                    Add(L("Interval    Correct / Entered|Interval    Benar / Diisi"));
                    for(int i=0;i<periods;i++) Add($"{i+1,3}         {r.right[i]} / {r.entered[i]}    "+new string('#',Math.Min(54,r.entered[i])));
                    continue;
                }
                if(r.id==8){
                    Add(L("Self-ratings from 1 to 5, reverse items adjusted. A dash means no data.|Penilaian diri 1 sampai 5 dengan pembalikan skor. Tanda strip berarti kosong."));
                    for(int i=0;i<5;i++)Add(L(Practice.Traits[i])+"    "+(r.Trait(i)==0?"-":r.Trait(i).ToString("0.0")));
                }
                if(r.id==4)Add(L("Read grids by row. / separates rows. # marks a filled square.|Baca per baris. / memisahkan baris. # menandai kotak terisi."));
                if(r.id==7)Add(L("A dash means no response. Times are in seconds.|Tanda strip berarti tidak ada respons. Waktu dalam detik."));
                string passage=null;
                int n=0;
                foreach(var q in r.items){
                    Add("");
                    if(passage!=q.passage){passage=q.passage;Add(passage);}
                    Add($"{++n}. {q.prompt}");
                    if(r.id==7){
                        Add($"   {q.response??"-"}    {q.reaction:0.00} s");continue;
                    }
                    if(q.diagram!=null && q.diagram[0]=='C'){
                        Add("      "+q.diagram[5]);
                        Add("    "+string.Join(" ",q.diagram.Skip(1).Take(4)));
                        Add("      "+q.diagram[6]);
                    }
                    else if(q.diagram!=null)Add("   "+Diagram(q.diagram));
                    if(r.id!=8)
                        for(int k=0;k<4;k++) Add($"   {(char)('A'+k)}. "+(q.diagram==null?q.options[k]:Diagram(q.options[k])));
                    string ans=q.answer<0?"-":r.id==8?q.options[q.answer]:((char)('A'+q.answer)).ToString();
                    Add(L("Your answer|Jawaban Anda")+"    "+ans);
                    if(r.id<5) Add(L("Key|Kunci")+$"    {(char)('A'+q.key)}    "+q.explanation);
                }
            }
            Directory.CreateDirectory(folder);
            string path=Path.Combine(folder,$"Grim-{now:yyyy-MM-dd_HH-mm-ss-fff}.pdf");
            File.WriteAllBytes(path,Pdf(lines));
            return path;
        }
        static string Diagram(string code)
        {
            if(code.Length==1)return code;
            if(code.Length==4)return string.Join("   ",code.Skip(1).Select(x=>Diagram("G"+x)));
            string rows=code[0]=='T'?code.Substring(1):new string("012783654".Select(c=>c==code[1]?'1':'0').ToArray());
            return rows.Insert(6,"/").Insert(3,"/").Replace('0','.').Replace('1','#');
        }
        // Core PDF fonts keep the export entirely offline and dependency free.
        static byte[] Pdf(List<string> lines)
        {
            const int rows=47;
            int pages=(lines.Count+rows-1)/rows;
            var objects=new List<string>{
                "<< /Type /Catalog /Pages 2 0 R >>",
                $"<< /Type /Pages /Count {pages} /Kids ["+string.Join(" ",Enumerable.Range(0,pages).Select(i=>$"{4+i*2} 0 R"))+"] >>",
                "<< /Type /Font /Subtype /Type1 /BaseFont /Courier >>"
            };
            string Esc(string s)=>s.Replace("\\","\\\\").Replace("(","\\(").Replace(")","\\)");
            for(int p=0;p<pages;p++)
            {
                objects.Add("<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F 3 0 R >> >> /Contents "+(5+2*p)+" 0 R >>");
                string stream="0.07 0.19 0.2 rg 0 771 595 71 re f 1 .78 .2 rg BT /F 18 Tf 38 799 Td (PLEASE ACCEPT ME!    /    GRIM & CO.) Tj ET\n"+
                    $"0.06 .18 .2 rg BT /F 10 Tf 38 746 Td 15 TL\n";
                foreach(string s in lines.Skip(p*rows).Take(rows))stream+="("+Esc(s)+") Tj T*\n";
                stream+=$"ET BT /F 10 Tf 38 24 Td (HR      /      {p+1} of {pages}) Tj ET\n";
                objects.Add($"<< /Length {Encoding.ASCII.GetByteCount(stream)} >>\nstream\n{stream}endstream");
            }
            var pdf=new StringBuilder("%PDF-1.4\n");
            string table=$"xref\n0 {objects.Count+1}\n0000000000 65535 f \n";
            for(int i=0;i<objects.Count;i++){
                table+=$"{pdf.Length:0000000000} 00000 n \n";
                pdf.Append($"{i+1} 0 obj\n{objects[i]}\nendobj\n");
            }
            int offset=pdf.Length;
            pdf.Append(table+$"trailer\n<< /Size {objects.Count+1} /Root 1 0 R >>\nstartxref\n{offset}\n%%EOF\n");
            return Encoding.ASCII.GetBytes(pdf.ToString());
        }
    }
}

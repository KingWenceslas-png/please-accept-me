namespace Hiring
{
    public sealed partial class Novel
    {
        public string[] Replies
        {
            get {
                switch(beat)
                {
                    case Beat.Dress:return Outfits;
                    case Beat.Hello:return new[]{L("I panicked a little.|Tadi aku panik."),L("The sink and I needed a chat.|Tadi aku curhat ke wastafel.")};
                    case Beat.Ask:return new[]{L("Why is the job open?|Kenapa posisinya kosong?"),L("What does Guntur look for?|Apa yang dicari Pak Guntur?")};
                    case Beat.Background:return new[]{L("Let me tell you about my project.|Saya mau cerita soal proyek saya."),L("I like finding small mistakes.|Saya suka mencari kesalahan kecil.")};
                    case Beat.Problem:return new[]{L("Check both against the original.|Cocokkan dengan dokumen asli."),L("Ask who sent each copy.|Tanya pengirim masing-masing.")};
                    case Beat.Tell:return new[]{L("I’m proud I finished.|Aku bangga bisa selesai."),L("I want another go.|Aku mau coba lagi."),L("First, lunch.|Makan dulu, deh.")};
                    default:return null;
                }
            }
        }
        public string Action
        {
            get {
                switch(beat){
                    case Beat.Wake:return L("Get out of bed|Bangun");
                    case Beat.Envelope:return L("Open the letter|Buka surat");
                    case Beat.Invitation:return L("Get dressed|Pilih pakaian");
                    case Beat.Forgot:return L("Find a print shop|Cari tempat fotokopi");
                    case Beat.Broken:return L("Rebuild my CV|Buat ulang CV");
                    case Beat.Printed:return L("Take the lift|Naik lift");
                    case Beat.Panic:return L("Run to the restroom|Lari ke toilet");
                    case Beat.Recovered:return L("Step outside|Keluar");
                    case Beat.TestTip:return L("Find room 704|Cari ruang 704");
                    case Beat.Door:return L("Knock|Ketuk pintu");
                    case Beat.Knock:return L("Sit down|Duduk");
                    case Beat.Feedback:return L("Take the test|Ikuti tes");
                    case Beat.Farewell:return L("Leave the office|Keluar ruangan");
                    case Beat.Reply:return L("Finish the story|Akhiri cerita");
                    default:return L("Next|Lanjut");
                }
            }
        }

        public string Text
        {
            get {
                switch(beat){
                    case Beat.Wake:return L("A scraping sound wakes me up. From my bed I can see the entire apartment. Both metres of it. Something just slid under the front door.|Aku terbangun karena suara gesekan. Dari kasur, seluruh apartemenku kelihatan. Dua meter penuh. Ada sesuatu menyelip di bawah pintu.");
                    case Beat.Envelope:return L("That seal… Grim & Co.! I applied for their records assistant job last month. I thought they’d forgotten me.|Cap ini… Grim & Co.! Bulan lalu aku melamar jadi staf arsip di sana. Kukira mereka sudah lupa.");
                    case Beat.Dress:return L("The dress code says “be yourself.” Which version can afford rent?|Katanya, “Jadilah diri sendiri.” Versi mana yang sanggup bayar sewa?");
                    case Beat.Lobby:return L("Made it. The lobby smells like lemon polish and somebody else’s promotion. Let’s see. Invitation, ID, printed CV…|Sampai juga. Lobi ini bau pengharum lemon dan promosi jabatan orang lain. Coba cek. Undangan, KTP, cetakan CV…");
                    case Beat.Forgot:return L("Oh no. My CV is still on the kitchen table. I have a copy on my phone. There’s a print shop next to the lift!|Aduh. CV-ku masih di meja makan. Untung ada salinannya di ponsel. Di sebelah lift ada tempat fotokopi!");
                    case Beat.Request:return L("Morning! Could you print my CV from my phone? I’ve got a test upstairs at nine.|Pagi, Mas! Bisa cetak CV dari ponsel saya? Jam sembilan saya ada tes di atas.");
                    case Beat.Copy:return L("One copy of your CV? Sure. Send it over. The printer’s just warming up. It’s been warming up since March.|Mau cetak CV satu lembar? Boleh. Kirim saja. Mesinnya lagi pemanasan. Sejak bulan Maret.");
                    case Beat.Broken:return L("Your file’s corrupted. Zero bytes. Even the blank page is missing. I can type up a new one if you talk fast.|Berkasnya rusak. Nol bita. Halaman kosongnya saja hilang. Saya bisa ketik ulang kalau kamu bisa cerita cepat.");
                    case Beat.Details:return L(new[]{
                        "Where did you study? A school or a qualification is enough.|Pendidikan terakhir? Nama sekolah atau jurusan saja cukup.",
                        "What experience should I put down? First job is a perfectly good answer.|Pengalamanmu apa? Kalau ini pekerjaan pertama juga boleh.",
                        "Who did you work with? A club or a volunteer group counts.|Pernah kerja di perusahaan atau organisasi apa? Komunitas juga boleh.",
                        "Give me one skill. I’ve used up the good adjectives.|Sebutkan satu keahlian. Stok kata sifat bagus saya sudah habis.",
                        "What have you made or helped organize that you’re proud of?|Proyek atau kegiatan apa yang paling kamu banggakan?",
                        "Last one. What do you do for fun when nobody’s billing you for it?|Terakhir. Hobimu apa kalau sedang bebas dari tagihan?"
                    }[field]);
                    case Beat.Printed:return T($"There you go, {name}. One paper copy and a very warm corner. Seventh floor. Don’t let the lift eat it.",$"Ini, {name}. Satu lembar, ujungnya masih hangat. Lantai tujuh, ya. Jangan sampai dimakan lift.");
                    case Beat.Lift:return L("Seven. I step out and the lift doors close behind me. The little arrow to room 704 suddenly looks a mile away.|Tujuh. Aku melangkah keluar dan pintu lift menutup. Tanda panah ke ruang 704 mendadak terasa jauh sekali.");
                    case Beat.Panic:return L("My heart’s racing. My hands won’t stop shaking. I’m having a panic attack. I need somewhere quiet for a moment.|Jantungku berdebar. Tanganku gemetar terus. Aku kena serangan panik. Aku butuh tempat tenang sebentar.");
                    case Beat.Recovered:return L("I put both hands on the cool sink. I can hear the tap dripping again. I’ll go out when I’m ready.|Kedua tanganku menempel di wastafel yang dingin. Suara tetesan air mulai terdengar lagi. Aku akan keluar kalau sudah siap.");
                    case Beat.Hello:return L("Hey, are you okay? I saw you rush past. Want me to wait with you a minute?|Hei, kamu nggak apa-apa? Tadi kulihat kamu lari. Mau kutemani sebentar?");
                    case Beat.Reassure:return greeting==0?L("Thank you for telling me. We’ve got time. I’ll stay here with you.|Makasih sudah cerita. Masih ada waktu, kok. Aku temani di sini."):L("That sink’s a good listener. I’m available too, if you’d like.|Wastafel itu pendengar yang baik. Aku juga bisa dengar kalau kamu mau.");
                    case Beat.Introduce:return T($"I’m Nara, junior HR. I work for Mr. Guntur. You’re {name}, right? I’m the one who slid that letter under your door.",$"Aku Nara, staf junior HR. Aku kerja sama Pak Guntur. Kamu {name}, kan? Aku yang menyelipkan surat tadi.");
                    case Beat.Clothes:return L(new[]{
                        "That midnight suit looks sharp. I wore one on day one. Three people asked me to fire them.|Setelan biru tuamu keren. Hari pertamaku pakai begitu, tiga orang minta kupecat.",
                        "I love that yellow cardigan. It’s the first bit of sunshine we’ve had up here since they bricked up the windows.|Aku suka kardigan kuning itu. Akhirnya ada sinar matahari sejak jendela kami ditembok.",
                        "Tiny chillies! You’ll match the emergency sambal in the stationery cupboard. Second shelf, behind the staples.|Motif cabai! Cocok dengan sambal darurat di lemari ATK. Rak kedua, belakang isi staples."
                    }[outfit]);
                    case Beat.Resume:return T($"May I see your CV? “{cv[4]}” catches my eye. Tell him what YOU did there. He once interviewed a whole committee by accident.",$"Boleh lihat CV-mu? “{cv[4]}” menarik. Ceritakan peranmu sendiri di sana. Dulu beliau pernah tidak sengaja mewawancarai satu panitia.");
                    case Beat.Vacancy:return T($"“{cv[5]}” under hobbies? Keep that. We file other people’s lives all day. It’s good to have one of your own.",$"Hobimu “{cv[5]}”? Biarkan tertulis. Seharian kami mengarsipkan hidup orang lain. Bagus kalau kamu punya hidup sendiri.");
                    case Beat.Ask:return L("You applied for records assistant. Before you go in, what would you like to know?|Kamu melamar jadi staf arsip. Sebelum masuk, ada yang mau kamu tanyakan?");
                    case Beat.Advice:return topic==0?
                        L("We just won the city’s lost-property contract. Twelve thousand umbrellas. One spreadsheet. That’s why we need another pair of eyes.|Kami baru dapat kontrak mengurus barang hilang milik kota. Dua belas ribu payung. Satu lembar kerja. Itu sebabnya kami butuh bantuan."):
                        L("He wants someone who can spot a duplicate and explain it without blaming the intern. I was the intern. He’s learning.|Beliau mau orang yang bisa menemukan data ganda dan menjelaskannya tanpa menyalahkan anak magang. Dulu aku anak magangnya. Beliau mulai belajar.");
                    case Beat.TestTip:return L("On number sequences, compare the gaps first. For reading, stick to what the memo says. |Untuk deret angka, cek selisihnya dulu. Untuk bacaan, pakai informasi di memo. ")+TimeAdvice;
                    case Beat.Door:return L("Room 704. A little plaque reads “Please knock. We’re still pretending there’s a process.”|Ruang 704. Ada tulisan kecil, “Harap mengetuk. Kami masih pura-pura ada prosedur.”");
                    case Beat.Knock:return L("Come in! Take the chair opposite me. The one without a resignation letter on it.|Masuk! Silakan duduk di depan saya. Pilih kursi yang tidak ada surat pengunduran dirinya.");
                    case Beat.Seat:return T($"Good morning, {name}. I’m Guntur. "+new[]{"Excellent suit. You’re making my tie nervous.","That cardigan is brighter than our financial outlook.","A chilli shirt. Finally, someone read the spice clause."}[outfit],
                        $"Selamat pagi, {name}. Saya Guntur. "+new[]{"Setelan yang bagus. Dasi saya jadi minder.","Kardigan Anda lebih cerah daripada prospek keuangan kami.","Kemeja cabai. Akhirnya ada yang baca pasal pedas."}[outfit]);
                    case Beat.Background:return T($"Education, “{cv[0]}”. Experience, “{cv[1]}”. I see “{cv[2]}” here too. What makes you a good fit for records?", $"Pendidikan, “{cv[0]}”. Pengalaman, “{cv[1]}”. Ada “{cv[2]}” juga. Kenapa Anda cocok di bagian arsip?");
                    case Beat.Pitch:return motivation==0?
                        T($"My example is “{cv[4]}”. I kept track of who was doing what and followed up on loose ends. I’d bring that habit here.",$"Contohnya proyek saya, “{cv[4]}”. Saya mencatat pembagian tugas dan menindaklanjuti pekerjaan yang belum selesai. Kebiasaan itu akan saya bawa ke sini."):
                        T($"I put “{cv[3]}” on my CV. Even when I’m in a hurry, I make time for a second pass. One wrong digit can send a file to the wrong person.",$"Saya menulis “{cv[3]}” di CV. Meski buru-buru, saya menyempatkan diri memeriksa ulang. Salah satu angka saja bisa membuat berkas salah kirim.");
                    case Beat.Response:return motivation==0?
                        T($"So “{cv[4]}” taught you to see a job through. Good. Our filing cabinets are full of promising beginnings.",$"Jadi lewat “{cv[4]}” Anda belajar menuntaskan pekerjaan. Bagus. Lemari kami penuh dengan permulaan yang menjanjikan."):
                        T($"An eye for detail and “{cv[3]}”. Useful. Last week a typo made a stapler our acting director.",$"Teliti dan punya keahlian “{cv[3]}”. Berguna. Minggu lalu gara-gara salah ketik, stapler jadi direktur sementara.");
                    case Beat.Problem:return L("Two forms arrive for the same umbrella. Different owners. What’s the first thing you do?|Ada dua formulir untuk payung yang sama. Pemiliknya berbeda. Apa yang Anda lakukan pertama kali?");
                    case Beat.Feedback:return (solution==0?
                        L("Good. Start with the original record. |Bagus. Mulai dari catatan asli. "):
                        L("Good. Check the source of each claim. |Bagus. Periksa sumber tiap klaim. "))+
                        L("Now for four timed tests. The order and difficulty come from a lottery drum. HR calls it a system.|Sekarang empat tes berbatas waktu. Urutan dan tingkat kesulitannya diundi. HR menyebutnya sistem.");
                    case Beat.Verdict:
                        string speed=speedTotal==0?L("No speed entries.|Tes kecepatan kosong."):T($"Speed: {speedCorrect} of {speedTotal} entries correct.",$"Kecepatan: {speedCorrect} dari {speedTotal} jawaban benar.");
                        return T($"Here are your results, {name}. You got {correct} out of {total} reasoning questions right. {speed}",$"Ini hasil Anda, {name}. Jawaban benar untuk penalaran sebanyak {correct} dari {total} soal. {speed}");
                    case Beat.Farewell:return (correct==total?L("A perfect reasoning score! I’ll check the machine. |Nilai penalaran sempurna! Saya periksa mesinnya dulu. "):
                        T($"For your next practice, start with {weak}. ",$"Untuk latihan berikutnya, mulai dari {weak}. "))+
                        L("We’ll be in touch once the umbrella situation clears up.|Kami akan menghubungi Anda setelah urusan payung selesai.");
                    case Beat.Outside:return T($"{name}! There you are. He’s already asked me to find a bigger stamp. How did it go?",$"{name}! Itu kamu. Beliau sudah minta kucarikan stempel lebih besar. Gimana tadi?");
                    case Beat.Tell:return T($"I got {correct} out of {total} on the reasoning tests. As for how I feel…",$"Penalaranku benar {correct} dari {total} soal. Kalau soal perasaanku…");
                    case Beat.Reply:return feeling==0?L("You came back through that door. That counts. Here, take the lift. I’ll keep your CV safe.|Kamu berani masuk ke sana. Itu berarti. Yuk, naik lift. CV-mu aman sama aku."):
                        feeling==1?L("I get it. Try the practice desk next time. Same tests, fewer people asking about umbrellas.|Aku paham. Coba mode latihan nanti. Tesnya sama, lebih sedikit yang tanya soal payung."):
                        L("Excellent answer. There’s a nasi padang place downstairs. My treat. HR owes me seven lunches.|Jawaban bagus. Di bawah ada rumah makan Padang. Aku traktir. HR masih utang tujuh makan siang.");
                    default:return "";
                }
            }
        }
    }
}

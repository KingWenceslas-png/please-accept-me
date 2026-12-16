# Please Accept Me!

![Mr. Guntur at the hiring desk in Please Accept Me!](Docs/Interview.png)

**English** · [Bahasa Indonesia](#bahasa-indonesia) · [Unity development](#unity-development)

Grim & Co. has one vacancy, a mountain of paperwork and a recruiter whose nephew has already applied. Mr. Guntur is ready to stamp something. Give him a reason.

**Please Accept Me!** is a single-player, bilingual practice game for job applicants. Build a timed session from nine recruitment-test exercises, or let HR shuffle four for you. After the interview, see where you lost time, work through explanations and keep a PDF of your results.

## First shift

1. Open **Please Accept Me.exe** from the extracted Windows build. Keep the executable, data folder and DLLs together. For a source checkout, follow [Unity development](#unity-development).
2. Use the lower-left language button to switch between English and Bahasa Indonesia. Start practice and enter an optional alias.
3. Select tests in the order you want to play them. Select a test again to remove it. **Shuffle four** chooses two cognitive tests, one speed test and a fourth distinct exercise, then shuffles their order. Big Five stays opt-in.
4. Pick Easy, Medium or Hard. Read the instructions before starting each timed section. The clock keeps running on the submission prompt. **Esc** pauses the exercise.
5. Select a row on the results sheet to review it. **My reports** opens previous PDF reports.

![Selecting modules and difficulty](Docs/Modules.png)

| Exercise | Easy | Medium | Hard |
| --- | --- | --- | --- |
| Logic | 10 in 15 min | 12 in 18 min | 15 in 18 min |
| Basic maths | 10 in 12 min | 12 in 15 min | 15 in 15 min |
| Reading | 6 in 10 min | 10 in 12 min | 10 in 9 min |
| Verbal analogies | 10 in 8 min | 12 in 8 min | 15 in 8 min |
| Spatial reasoning | 8 in 12 min | 10 in 14 min | 12 in 14 min |
| Kraepelin | 8 × 20 s | 10 × 20 s | 12 × 15 s |
| Pauli | 4 × 30 s | 5 × 30 s | 6 × 30 s |
| Word association | 16 × 9 s | 24 × 7 s | 24 × 5 s |
| Big Five | 25 in 10 min | 25 in 8 min | 25 in 6 min |

### Controls and scoring

- **Reasoning.** Click an answer or use A–D or 1–4. Left and right arrows revisit questions. Unanswered items count toward the denominator. The combined accuracy covers the five cognitive exercises only.
- **Kraepelin and Pauli.** Add the highlighted pair and enter just the last digit with 0–9 or the on-screen keypad. For 9 + 7, press 6. Kraepelin climbs a column and resets on the bell. Pauli moves down a continuous stream. Compare correct entries, mistakes and pace by interval. An early submission can leave a partial interval.
- **Word association.** Type one word and press Enter. The report records the word and elapsed time, with a dash for missed cues.
- **Big Five.** Rate each statement from 1 to 5. The five self-rating averages reverse the negatively keyed statements and exclude skipped items. Emotional stability is shown in the positive direction.

This game is for practice and self-reflection. It does not diagnose a condition, predict hiring outcomes or provide a validated selection score. The satire is aimed at the hiring process.

### Local records

The game writes a PDF after the final section. Reports include the alias, answers, word associations and timings. They are ordinary unencrypted files on this device. **My reports → Open folder** lets you manage them. On Windows the folder is normally `%USERPROFILE%\AppData\LocalLow\KingWenceslas\Please Accept Me!\Reports`. Discarding a session removes the current attempt from play. There is no mid-session save. Language and sound preferences persist separately.

## Bahasa Indonesia

Di Grim & Co. ada satu lowongan, setumpuk berkas, dan keponakan Pak Guntur yang juga ikut melamar. Stempel sudah siap. Sekarang giliran Anda.

**Please Accept Me!** adalah gim latihan psikotes kerja untuk satu pemain. Pilih sendiri urutan latihan atau gunakan **Acak empat** untuk mendapatkan kombinasi tes. Pilih tingkat **Mudah**, **Sedang**, atau **Sulit**. Tabel di atas menunjukkan jumlah soal dan durasi tiap modul.

![Pilihan modul dalam Bahasa Indonesia](Docs/Modul.png)

1. Jalankan **Please Accept Me.exe** dari folder hasil ekstraksi. Gunakan tombol bahasa di kiri bawah untuk memilih Bahasa Indonesia.
2. Pilih **Mulai latihan**. Nama alias boleh dikosongkan. Klik modul sesuai urutan yang diinginkan. Klik lagi untuk membatalkan pilihan. Big Five bersifat opsional.
3. Baca petunjuk sebelum menyalakan waktu. Gunakan **Esc** untuk menjeda. Waktu tetap berjalan selama konfirmasi pengumpulan jawaban.
4. Untuk soal pilihan ganda, gunakan tetikus atau tombol 1–4. Gunakan panah kiri dan kanan untuk berpindah soal. Pada Kraepelin dan Pauli, masukkan angka satuan dari jumlah dua angka yang disorot. Kraepelin bergerak ke atas dan berganti kolom saat bel berbunyi. Pauli bergerak ke bawah secara berkelanjutan.
5. Pada asosiasi kata, ketik satu kata dan tekan Enter. Pada Big Five, beri nilai 1–5 sesuai kebiasaan Anda. Kedua modul ini tidak memiliki kunci jawaban.
6. Klik tiap baris hasil untuk melihat pembahasan. Buka **Laporan saya** untuk melihat PDF sesi sebelumnya. PDF memuat alias, jawaban, dan waktu respons. Berkas tersimpan tanpa enkripsi di perangkat Anda. Kelola berkas melalui **Buka folder**.

Gim ini ditujukan untuk latihan dan refleksi diri. Hasilnya tidak menentukan kelulusan kerja dan tidak dapat digunakan sebagai diagnosis psikologis.

## Unity development

- Open this repository root in Unity Hub with **Unity 6000.7.0f1** and Windows Build Support. Open [Assets/Interview.unity](Assets/Interview.unity) and press Play. The scene contains a bootstrap object. The camera, meshes, materials, animation, audio and interface are constructed at runtime.
- Run **Interview → Run practice checks** for both languages, three difficulties and 30 seeds. Sample reports go into `Builds/Checks`.
- Run **Interview → Build Windows** to produce `Builds/Windows/Please Accept Me.exe`. The build also copies the two font licenses. Generated builds, caches and reference checkouts stay outside version control.
- To capture screens, run the editor with `-executeMethod ProjectTools.Preview` in batch mode and then launch the player in `Builds/Preview` with a graphics window. Only that preview build has the automated walkthrough. It saves screenshots under `Builds/Checks` and exits.

| Where | What to change |
| --- | --- |
| [Practice.cs](Assets/Scripts/Practice.cs) | Session rules, timers, scoring, generators and difficulty tables |
| [Bank.txt](Assets/Resources/Bank.txt) and [English.txt](Assets/Resources/English.txt) | Pipe-delimited question banks. P and R pair passages with questions. A marks analogies, B self-ratings and W word cues. |
| [Interview.cs](Assets/Scripts/Interview.cs) and [Exercises.cs](Assets/Scripts/Exercises.cs) | Menu flow, exercise controls and results |
| [Office.cs](Assets/Scripts/Office.cs) and [Office.shader](Assets/Resources/Office.shader) | Low-poly recruiter, furniture, lighting and animation |
| [Stationery.cs](Assets/Scripts/Stationery.cs) and [Badge.cs](Assets/Editor/Badge.cs) | Interface, title lettering, symbols and launcher icon |
| [Report.cs](Assets/Scripts/Report.cs) | Local PDF writer and summary calculations |

### Origins and credits

Based on [Psikotes Rekrutmen V3](https://github.com/KingWenceslas-png/psychological-test/tree/399ada5aa134a87c3b5a8602f962ace39ff149c6/psikotes-v3). This adaptation uses the V3 module schedule and balanced shuffle, Indonesian reading and analogy banks, word cues and Big Five prompts. The English material, procedural logic, maths and spatial questions are adapted for this game. Difficulty is chosen before play. The game runs locally without Apps Script, Sheets or Drive. Word responses are presented for reflection without automated sentiment labels.

Grim & Co., Mr. Guntur, the desk scene, stamp and icons were created for this project. [Anton](https://github.com/google/fonts/tree/main/ofl/anton) and [Lato](https://github.com/google/fonts/tree/main/ofl/lato) are distributed with their [Anton license](Docs/Anton-OFL.txt) and [Lato license](Docs/Lato-OFL.txt).

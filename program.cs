using System;
using System.IO;

class ProgramSkorboard
{
    // ==============================
    // TAHAP 2 - VARIABEL DAN ARRAY
    // ==============================
    // Oke, pada tahap ini kita mendeklarasikan variabel dan array yang akan jadi tempat penyimpanan data program scoreboard.
    // Gampangnya, bagian ini seperti tempat naruh catatan bersama: menu-menu yang berbeda tetap bisa membaca dan memperbarui data turnamen yang sama.
    // Variabel biasa dipakai untuk menyimpan satu informasi, misalnya cabang olahraga yang dipilih, nama regulasi, aturan poin, jumlah tim, dan jumlah pertandingan.
    // Sementara itu, array dipakai kalau datanya lebih dari satu, seperti daftar nama tim, statistik setiap tim, dan hasil pertandingan yang sudah dimasukkan.
    // Statistik tim disimpan dalam array dua dimensi karena setiap tim punya beberapa jenis catatan, seperti jumlah menang, seri, kalah, skor, selisih skor, dan poin.
    // Data pertandingan juga disimpan dalam array dua dimensi; tiap baris mewakili satu pertandingan, sedangkan kolomnya menyimpan tim yang bermain, skor, dan pemenang penalti jika ada.
    // Nama dan statistik versi "Urut" disiapkan terpisah supaya nanti klasemen bisa diurutkan tanpa mengubah urutan asli daftar tim.
    // Jadi, di tahap ini belum ada hasil klasemen yang ditampilkan. Harapannya, semua tempat penyimpanan data sudah siap dipakai tahap berikutnya untuk membuat turnamen, mencatat pertandingan, menghitung statistik, dan menampilkan hasilnya.

    // Variabel untuk menyimpan cabang olahraga dan regulasi turnamen
    static string cabangOlahraga = ""; // cabangnya ada Sepak Bola, Futsal, Bola Basket, Bola Voli, Bulu Tangkis Beregu
    static string namaRegulasi = ""; // nama regulasi yang dipilih, misalnya "Modern", "Head-to-Head First", "Klasik", dll.
    static int jenisRegulasi = 0; // jenis regulasi yang dipilih, misalnya 1 untuk Modern, 2 untuk Head-to-Head First, dll.

    // Variabel untuk menyimpan aturan poin
    static int poinMenang = 0; // poin yang diberikan untuk tim yang menang
    static int poinSeri = 0; // poin yang diberikan untuk tim yang seri
    static int poinKalah = 0; // poin yang diberikan untuk tim yang kalah
    static bool menggunakanSeri = false; // apakah regulasi memperbolehkan hasil seri atau tidak

    // Variabel untuk menyimpan data tim
    static int jumlahTim = 0; // jumlah tim yang berpartisipasi dalam turnamen
    static string[] namaTim = new string[20]; // array untuk menyimpan nama tim, maksimal 20 tim
    static string[] namaTimUrut = new string[20]; // array untuk menyimpan nama tim yang sudah diurutkan berdasarkan peringkat

    // Kolom statistik:
    // 0 = Jumlah Pertandingan
    // 1 = Menang
    // 2 = Seri
    // 3 = Kalah
    // 4 = Skor Memasukkan
    // 5 = Skor Kemasukan
    // 6 = Selisih Skor
    // 7 = Poin
    // 8 = Peringkat
    static int[,] statistikTim = new int[20, 9]; // array untuk menyimpan statistik tim, maksimal 20 tim dan 9 kolom statistik
    static int[,] statistikTimUrut = new int[20, 9]; // array untuk menyimpan statistik tim yang sudah diurutkan berdasarkan peringkat

    // Kolom pertandingan:
    // 0 = Indeks tim pertama
    // 1 = Indeks tim kedua
    // 2 = Skor tim pertama
    // 3 = Skor tim kedua
    // 4 = Pemenang adu penalti (indeks tim, -1 jika tidak ada)
    static int[,] dataPertandingan = new int[200, 5]; // array untuk menyimpan data pertandingan, maksimal 200 pertandingan dan 5 kolom data

    static int jumlahPertandingan = 0; // jumlah pertandingan yang sudah dimasukkan
    static string namaFile = "data_turnamen.txt"; // nama file untuk menyimpan data turnamen


    // ==============================
    // TAHAP 1 - KERANGKA PROGRAM
    // ==============================
    //aku akan jelasin tahap 1 ini secara detail, dan juga keputusan untuk memilih tipe perulangan yang tepat.
    // Nah, ini tahap untuk mengatur alur utama dan memilih role pengguna.
    // Fungsinya: menampilkan menu berulang, lalu mengarahkan pengguna ke menu Admin, Operator, atau Viewer.
    // Harapan outputnya: menu role muncul minimal sekali; pilihan 0 menyimpan data lalu menutup program.

    // Method Main merupakan titik awal program dan menampilkan pilihan sesuai role.
    static void Main()
    {
        MuatDataDiam();

        int pilihanRole;

        do
        {
            Console.Clear();
            Console.WriteLine("================================");
            Console.WriteLine("       PROGRAM SKORBOARD");
            Console.WriteLine("================================");
            Console.WriteLine("1. Admin");
            Console.WriteLine("2. Operator");
            Console.WriteLine("3. Viewer");
            Console.WriteLine("0. Keluar");
            Console.WriteLine("================================");
            Console.Write("Pilih role: ");

            if (!int.TryParse(Console.ReadLine(), out pilihanRole))
            {
                pilihanRole = -1;
            }

            switch (pilihanRole)
            {
                case 1:
                    MenuAdmin(); // oke jadi aku jelasin, menu admin tuh jobdescnya adalah mengatur turnamen dan menggunakan seluruh fitur program, termasuk membuat turnamen, input pertandingan, melihat klasemen, melihat riwayat pertandingan, mengubah regulasi, membandingkan regulasi, mereset turnamen, menyimpan data ke file TXT, dan memuat data dari file TXT.
                    break;
                case 2:
                    MenuOperator(); // oke jadi aku jelasin, menu operator tuh jobdescnya adalah hanya dapat memasukkan pertandingan dan melihat data turnamen, termasuk input pertandingan, melihat klasemen, melihat riwayat pertandingan, dan menyimpan data ke file TXT.
                    break;
                case 3:
                    MenuViewer(); // oke jadi aku jelasin, menu viewer tuh jobdescnya adalah hanya dapat melihat klasemen dan riwayat pertandingan, termasuk melihat klasemen dan melihat riwayat pertandingan.
                    break;
                case 0:
                    SimpanData(); // Simpan data sebelum keluar
                    Console.WriteLine("Data turnamen disimpan.");
                    Console.WriteLine("Terima kasih telah menggunakan program.");
                    break;
                default:
                    Console.WriteLine("Pilihan tidak valid!");
                    Console.ReadKey(); // Tunggu pengguna menekan tombol sebelum mengulang menu
                    break;
            }
        } while (pilihanRole != 0);
    }


    // ==============================
    // MENU ADMIN
    // ==============================
    // Jembatan tahap: setelah memilih Admin, pengguna masuk ke kumpulan fitur pengelolaan turnamen.
    // Fungsinya: memanggil aksi sesuai pilihan dan kembali ke menu ini sampai pengguna memilih 0.
    // Harapan outputnya: hanya fitur Admin yang tersedia, dengan hasil sesuai aksi yang dipilih.

    // Admin dapat mengatur turnamen dan menggunakan seluruh fitur program.
    static void MenuAdmin()
    {
        int pilihan;

        do
        {
            Console.Clear();
            Console.WriteLine("================================");
            Console.WriteLine("           MENU ADMIN");
            Console.WriteLine("================================");
            Console.WriteLine("1. Buat Turnamen");
            Console.WriteLine("2. Input Pertandingan");
            Console.WriteLine("3. Lihat Klasemen");
            Console.WriteLine("4. Lihat Riwayat Pertandingan");
            Console.WriteLine("5. Ubah Regulasi");
            Console.WriteLine("6. Bandingkan Regulasi");
            Console.WriteLine("7. Reset Turnamen");
            Console.WriteLine("8. Simpan Data TXT"); // oke jadi aku jelasin, menu admin ini memiliki beberapa pilihan, termasuk membuat turnamen, input pertandingan, melihat klasemen, melihat riwayat pertandingan, mengubah regulasi, membandingkan regulasi, mereset turnamen, menyimpan data ke file TXT, dan memuat data dari file TXT.
            Console.WriteLine("9. Muat Data TXT");
            Console.WriteLine("0. Kembali");
            Console.WriteLine("================================");
            Console.Write("Pilih menu: ");

            if (!int.TryParse(Console.ReadLine(), out pilihan))
            {
                pilihan = -1;
            }

            switch (pilihan)
            {
                case 1:
                    BuatTurnamen();
                    break;
                case 2:
                    InputPertandingan();
                    break;
                case 3:
                    TampilkanKlasemen();
                    break;
                case 4:
                    TampilkanRiwayat();
                    break;
                case 5:
                    UbahRegulasi();
                    break;
                case 6:
                    BandingkanRegulasi();
                    break;
                case 7:
                    ResetTurnamen();
                    break;
                case 8:
                    SimpanData();
                    break;
                case 9:
                    MuatData(); // nah kalo ini untuk memuat data dari file TXT, jadi admin bisa memuat data turnamen yang sudah disimpan sebelumnya.
                    break;
                case 0:
                    Console.WriteLine("Keluar dari menu admin.");
                    break;
                default:
                    Console.WriteLine("Pilihan tidak valid!");
                    Console.ReadKey();
                    break;
            }
        } while (pilihan != 0);
    }


    // ==============================
    // MENU OPERATOR
    // ==============================
    // Jembatan tahap: menu ini membatasi akses ke pekerjaan operasional pertandingan.
    // Fungsinya: memberi akses untuk input pertandingan, melihat data, dan menyimpan data.
    // Harapan outputnya: Operator tidak mendapat pilihan untuk membuat atau mengatur ulang turnamen.

    // Operator hanya dapat memasukkan pertandingan dan melihat data turnamen.
    static void MenuOperator() // nah kalo ini untuk menu operator, jadi operator hanya bisa input pertandingan, lihat klasemen, lihat riwayat pertandingan, dan simpan data ke file TXT.
    {
        int pilihan;

        do
        {
            Console.Clear();
            Console.WriteLine("================================");
            Console.WriteLine("         MENU OPERATOR");
            Console.WriteLine("================================");
            Console.WriteLine("1. Input Pertandingan");
            Console.WriteLine("2. Lihat Klasemen");
            Console.WriteLine("3. Lihat Riwayat Pertandingan");
            Console.WriteLine("4. Simpan Data TXT");
            Console.WriteLine("0. Kembali");
            Console.WriteLine("================================");
            Console.Write("Pilih menu: ");

            if (!int.TryParse(Console.ReadLine(), out pilihan))
            {
                pilihan = -1;
            }

            switch (pilihan)
            {
                case 1:
                    InputPertandingan();
                    break;
                case 2:
                    TampilkanKlasemen();
                    break;
                case 3:
                    TampilkanRiwayat();
                    break;
                case 4:
                    SimpanData();
                    break;
                case 0:
                    break;
                default:
                    Console.WriteLine("Pilihan tidak valid!");
                    Console.ReadKey();
                    break;
            }
        } while (pilihan != 0);
    }


    // ==============================
    // MENU VIEWER
    // ==============================
    // Jembatan tahap: Viewer hanya masuk ke bagian baca data, tanpa mengubah isi turnamen.
    // Fungsinya: menampilkan klasemen atau riwayat sampai pengguna memilih 0.
    // Harapan outputnya: yang tampil hanya pilihan untuk melihat data.

    // Viewer hanya dapat melihat klasemen dan riwayat pertandingan.
    static void MenuViewer()
    {
        int pilihan;

        do
        {
            Console.Clear();
            Console.WriteLine("================================");
            Console.WriteLine("          MENU VIEWER");
            Console.WriteLine("================================");
            Console.WriteLine("1. Lihat Klasemen");
            Console.WriteLine("2. Lihat Riwayat Pertandingan");
            Console.WriteLine("0. Kembali");
            Console.WriteLine("================================");
            Console.Write("Pilih menu: ");

            if (!int.TryParse(Console.ReadLine(), out pilihan))
            {
                pilihan = -1;
            }

            switch (pilihan)
            {
                case 1:
                    TampilkanKlasemen(); // nah kalo ini untuk menu viewer, jadi viewer hanya bisa lihat klasemen dan lihat riwayat pertandingan.
                    break;
                case 2:
                    TampilkanRiwayat(); // nah kalo ini untuk menu viewer, jadi viewer hanya bisa lihat klasemen dan lihat riwayat pertandingan.
                    break;
                case 0:
                    break;
                default:
                    Console.WriteLine("Pilihan tidak valid!");
                    Console.ReadKey();
                    break;
            }
        } while (pilihan != 0);
    }


    // ==============================
    // TAHAP 3 - MEMBUAT TURNAMEN
    // ==============================
    // Nah, di tahap ini kita menyiapkan turnamen: pilih cabang olahraga, regulasi, lalu daftar tim.
    // Fungsinya: memastikan data dasar turnamen tersedia sebelum pertandingan bisa dicatat.
    // Harapan outputnya: ringkasan turnamen baru tampil dan datanya langsung disimpan.

    // Method ini memilih cabang olahraga, regulasi, dan memasukkan daftar tim.
    static void BuatTurnamen()
    {
        int pilihanOlahraga;

        Console.Clear();
        Console.WriteLine("================================");
        Console.WriteLine("          BUAT TURNAMEN");
        Console.WriteLine("================================");
        Console.WriteLine("1. Sepak Bola");
        Console.WriteLine("2. Futsal");
        Console.WriteLine("3. Bola Basket");
        Console.WriteLine("4. Bola Voli");
        Console.WriteLine("5. Bulu Tangkis Beregu");
        Console.WriteLine("================================");
        Console.Write("Pilih cabang olahraga: ");

        if (!int.TryParse(Console.ReadLine(), out pilihanOlahraga)) // int try parse adalah method yang digunakan untuk mencoba mengubah string menjadi integer, jika berhasil maka akan mengembalikan true dan menyimpan nilai integer ke variabel pilihanOlahraga, jika gagal maka akan mengembalikan false dan tidak mengubah nilai variabel pilihanOlahraga.
        {
            pilihanOlahraga = -1; // jika input tidak valid, set pilihanOlahraga ke -1 agar masuk ke default case
        }

        switch (pilihanOlahraga)
        {
            case 1:
                cabangOlahraga = "Sepak Bola";
                break;
            case 2:
                cabangOlahraga = "Futsal";
                break;
            case 3:
                cabangOlahraga = "Bola Basket";
                break;
            case 4:
                cabangOlahraga = "Bola Voli";
                break;
            case 5:
                cabangOlahraga = "Bulu Tangkis Beregu";
                break;
            default:
                Console.WriteLine("Pilihan olahraga tidak valid!");
                Console.ReadKey();
                return;
        }

        PilihRegulasi(); // nah jadi ini method untuk memilih regulasi sesuai cabang olahraga yang dipilih, dan akan mengatur variabel namaRegulasi, jenisRegulasi, poinMenang, poinSeri, poinKalah, dan menggunakanSeri sesuai regulasi yang dipilih.

        // Turnamen baru dimulai tanpa membawa data pertandingan sebelumnya.
        // Reset jumlahnya saja cukup karena data yang dibaca program dibatasi oleh jumlahPertandingan.
        jumlahPertandingan = 0; // Turnamen baru dimulai tanpa menghitung pertandingan dari turnamen sebelumnya.
        InputDaftarTim(); // Minta jumlah peserta dan nama-namanya sebelum ringkasan turnamen ditampilkan.

        Console.Clear(); // Bersihkan formulir input agar ringkasan turnamen baru terlihat rapi.
        Console.WriteLine("================================"); // Cetak batas atas ringkasan.
        Console.WriteLine("       TURNAMEN BERHASIL DIBUAT"); // Konfirmasi bahwa pengaturan awal turnamen selesai.
        Console.WriteLine("================================"); // Tutup judul ringkasan.
        Console.WriteLine($"Cabang olahraga : {cabangOlahraga}"); // Tampilkan cabang yang baru dipilih.
        Console.WriteLine($"Regulasi        : {namaRegulasi}"); // Tampilkan regulasi yang dikaitkan dengan cabang.
        Console.WriteLine($"Jumlah tim      : {jumlahTim}"); // Tampilkan banyaknya tim yang berhasil dimasukkan.
        Console.WriteLine("--------------------------------"); // Pisahkan info umum dari daftar nama tim.
        Console.WriteLine("Daftar Tim:"); // Beri judul untuk daftar peserta.

        for (int i = 0; i < jumlahTim; i++) // Berjalan pada seluruh slot nama tim yang baru diisi.
        { // Awal menampilkan satu peserta.
            Console.WriteLine($"{i + 1}. {namaTim[i]}"); // Nomor tampilan mulai dari 1 walau indeks array mulai dari 0.
        } // Semua nama tim sudah ditampilkan dalam ringkasan.

        SimpanData(); // Simpan identitas turnamen dan daftar tim agar bisa dimuat lagi.
        Console.WriteLine("================================"); // Cetak batas bawah ringkasan.
        Console.WriteLine("Data turnamen otomatis disimpan."); // Beri tahu data baru sudah diarahkan ke file TXT.
        Console.WriteLine("Tekan tombol apa saja untuk kembali."); // Instruksikan cara menutup halaman konfirmasi.
        Console.ReadKey(); // Tahan layar supaya ringkasan sempat dibaca.
    }


    // ==============================
    // MEMILIH REGULASI
    // ==============================
    // Jembatan tahap: setelah cabang olahraga dipilih, bagian ini mencocokkan regulasi yang tersedia.
    // Fungsinya: mengisi aturan poin dan menentukan apakah pertandingan boleh seri.
    // Harapan outputnya: pilihan yang valid tersimpan; pilihan yang salah diminta ulang.

    // Pilihan regulasi disesuaikan dengan cabang olahraga yang dipilih.
    static void PilihRegulasi() // Method ini menampilkan dan menyimpan regulasi yang cocok dengan cabang olahraga aktif.
    { // Mulai isi method; semua perubahan di bawah ini memperbarui pengaturan global turnamen.
        int pilihanRegulasi; // Menampung nomor regulasi yang diketik pengguna sebelum dicocokkan dengan cabang.
        bool pilihanValid; // Penanda untuk menghentikan pengulangan hanya setelah pilihan berhasil dikenali.

        do // Ulangi pemilihan agar input yang salah tidak membuat turnamen memakai pengaturan yang belum valid.
        { // Awal satu putaran pemilihan regulasi.
            pilihanValid = false; // Anggap pilihan belum valid dulu; nanti jadi true hanya pada cabang pilihan yang cocok.
            Console.Clear(); // Bersihkan tampilan lama agar daftar regulasi lebih mudah dibaca.
            Console.WriteLine("================================"); // Gambar garis atas untuk memisahkan judul menu.
            Console.WriteLine("          PILIH REGULASI"); // Beri tahu pengguna bahwa bagian ini meminta pilihan aturan turnamen.
            Console.WriteLine("================================"); // Tutup bagian judul sebelum menampilkan pilihan.

            switch (cabangOlahraga) // Tentukan daftar pilihan berdasarkan cabang yang sudah dipilih sebelumnya.
            { // Awal daftar kemungkinan cabang olahraga.
                case "Sepak Bola": // Jalankan bagian ini kalau cabang aktif adalah sepak bola.
                    Console.WriteLine("1. Modern (3-1-0)"); // Tampilkan regulasi dengan 3 poin menang, 1 seri, dan 0 kalah.
                    Console.WriteLine("2. Head-to-Head First (3-1-0)"); // Tampilkan opsi sepak bola yang memakai hasil langsung sebagai tie-break.
                    Console.WriteLine("3. Klasik (2-1-0)"); // Tampilkan aturan klasik dengan 2 poin menang dan 1 poin seri.
                    break; // Hentikan switch supaya daftar cabang lain tidak ikut ditampilkan.
                case "Futsal": // Jalankan bagian ini kalau cabang aktif adalah futsal.
                    Console.WriteLine("1. Standar (Menang 3, Seri 1, Kalah 0)"); // Tampilkan aturan futsal yang mengizinkan seri.
                    Console.WriteLine("2. Tanpa Seri dengan Adu Penalti"); // Tampilkan aturan yang menentukan pemenang seri lewat penalti.
                    break; // Hentikan switch setelah pilihan futsal selesai ditampilkan.
                case "Bola Basket": // Jalankan bagian ini kalau cabang aktif adalah bola basket.
                    Console.WriteLine("1. Standar (Menang 2, Kalah 1)"); // Beri tahu bahwa menang bernilai 2 dan kalah tetap mendapat 1 poin.
                    Console.WriteLine("2. Persentase Kemenangan"); // Tampilkan opsi yang mengurutkan tim berdasarkan rasio kemenangan.
                    break; // Hentikan switch supaya pilihan cabang lain tidak tercetak.
                case "Bola Voli": // Jalankan bagian ini kalau cabang aktif adalah bola voli.
                    Console.WriteLine("1. Poin Berdasarkan Set (3-0/3-1: 3-0, 3-2: 2-1)"); // Tampilkan opsi yang membedakan nilai menang berdasarkan skor set.
                    Console.WriteLine("2. Kemenangan Sederhana (Menang 2, Kalah 0)"); // Tampilkan opsi yang hanya memberi poin berdasarkan menang atau kalah.
                    break; // Hentikan switch setelah dua opsi voli dicetak.
                case "Bulu Tangkis Beregu": // Jalankan bagian ini kalau cabang aktif adalah pertandingan beregu bulu tangkis.
                    Console.WriteLine("1. Kemenangan Pertemuan (Menang 2, Kalah 0)"); // Tampilkan opsi yang menilai hasil pertemuan tim secara keseluruhan.
                    Console.WriteLine("2. Poin Pertandingan Individu"); // Tampilkan opsi yang menjumlahkan partai individu yang dimenangi.
                    break; // Hentikan switch setelah daftar regulasi bulu tangkis selesai.
            } // Selesai memilih daftar opsi yang sesuai dengan cabang olahraga.

            Console.WriteLine("================================"); // Pisahkan pilihan regulasi dari instruksi input.
            Console.Write("Pilih regulasi: "); // Minta nomor pilihan tanpa pindah baris agar input muncul setelah prompt.

            if (!int.TryParse(Console.ReadLine(), out pilihanRegulasi)) // Coba ubah teks input menjadi angka; false berarti isinya bukan bilangan bulat.
            { // Jalankan fallback kalau input kosong atau tidak bisa diparse.
                pilihanRegulasi = -1; // Pakai angka yang tidak valid supaya tidak cocok dengan opsi mana pun.
            } // Selesai menangani input yang bukan angka.

            switch (cabangOlahraga) // Cocokkan nomor yang dipilih dengan aturan khusus cabang yang aktif.
            { // Awal pemetaan nomor menu ke data regulasi.
                case "Sepak Bola": // Pemetaan ini hanya berlaku untuk opsi sepak bola.
                    if (pilihanRegulasi == 1) // Cek apakah pengguna memilih opsi Modern.
                    { // Awal pengaturan Modern.
                        jenisRegulasi = 1; // Simpan ID regulasi agar bisa dikenali saat hitung dan saat simpan ke TXT.
                        namaRegulasi = "Modern"; // Simpan nama yang akan ditampilkan di menu dan klasemen.
                        poinMenang = 3; poinSeri = 1; poinKalah = 0; // Atur nilai poin untuk menang, seri, dan kalah.
                        menggunakanSeri = true; pilihanValid = true; // Izinkan seri dan tandai pilihan sudah berhasil dikenali.
                    } // Selesai mengatur regulasi Modern.
                    else if (pilihanRegulasi == 2) // Kalau bukan opsi 1, cek pilihan Head-to-Head First.
                    { // Awal pengaturan Head-to-Head First.
                        jenisRegulasi = 2; // Simpan ID yang dipakai pengurutan klasemen untuk mengaktifkan tie-break Head-to-Head.
                        namaRegulasi = "Head-to-Head First"; // Simpan label regulasi untuk ditampilkan ke pengguna.
                        poinMenang = 3; poinSeri = 1; poinKalah = 0; // Aturan poin dasarnya sama dengan Modern.
                        menggunakanSeri = true; pilihanValid = true; // Pertandingan boleh seri dan nomor pilihan dinyatakan valid.
                    } // Selesai mengatur Head-to-Head First.
                    else if (pilihanRegulasi == 3) // Kalau bukan 1 atau 2, cek opsi Klasik.
                    { // Awal pengaturan Klasik.
                        jenisRegulasi = 3; // Simpan ID unik untuk membedakan Klasik dari dua regulasi lain.
                        namaRegulasi = "Klasik"; // Simpan nama yang nanti ditampilkan.
                        poinMenang = 2; poinSeri = 1; poinKalah = 0; // Atur sistem poin klasik: menang 2, seri 1, kalah 0.
                        menggunakanSeri = true; pilihanValid = true; // Izinkan hasil seri dan akhiri pengulangan jika tidak ada masalah.
                    } // Selesai mengatur Klasik.
                    break; // Keluar dari switch cabang karena pemetaan sepak bola sudah selesai.

                case "Futsal": // Pemetaan ini hanya berlaku untuk futsal.
                    if (pilihanRegulasi == 1) // Cek apakah pengguna memilih regulasi futsal Standar.
                    { // Awal pengaturan Standar futsal.
                        jenisRegulasi = 4; // Simpan ID regulasi Standar futsal.
                        namaRegulasi = "Standar"; // Simpan nama regulasi untuk menu dan klasemen.
                        poinMenang = 3; poinSeri = 1; poinKalah = 0; // Atur poin standar futsal.
                        menggunakanSeri = true; pilihanValid = true; // Hasil seri diperbolehkan dan pilihan dinyatakan valid.
                    } // Selesai mengatur Standar futsal.
                    else if (pilihanRegulasi == 2) // Kalau bukan opsi 1, cek aturan tanpa seri dengan penalti.
                    { // Awal pengaturan futsal adu penalti.
                        jenisRegulasi = 5; // Simpan ID yang dipakai validasi skor dan hitung poin penalti.
                        namaRegulasi = "Tanpa Seri dengan Adu Penalti"; // Simpan nama lengkap untuk menjelaskan aturan aktif.
                        poinMenang = 3; poinSeri = 0; poinKalah = 0; // Nilai poin umum; hasil seri nanti ditangani khusus lewat penalti.
                        menggunakanSeri = false; pilihanValid = true; // Tandai hasil seri tidak berdiri sendiri dan pilihan sudah valid.
                    } // Selesai mengatur futsal adu penalti.
                    break; // Keluar dari pemetaan futsal.

                case "Bola Basket": // Pemetaan ini hanya berlaku untuk bola basket.
                    if (pilihanRegulasi == 1) // Cek apakah pengguna memilih sistem poin Standar.
                    { // Awal pengaturan basket Standar.
                        jenisRegulasi = 6; // Simpan ID regulasi Standar basket.
                        namaRegulasi = "Standar"; // Simpan label regulasi.
                        poinMenang = 2; poinSeri = 0; poinKalah = 1; // Atur nilai: menang 2, seri 0, kalah 1.
                        menggunakanSeri = false; pilihanValid = true; // Basket tidak mengizinkan seri dan pilihan ini valid.
                    } // Selesai mengatur basket Standar.
                    else if (pilihanRegulasi == 2) // Kalau bukan opsi 1, cek sistem persentase kemenangan.
                    { // Awal pengaturan Persentase Kemenangan.
                        jenisRegulasi = 7; // Simpan ID yang menandakan klasemen memakai rasio menang.
                        namaRegulasi = "Persentase Kemenangan"; // Simpan nama regulasi yang akan ditampilkan.
                        poinMenang = 1; poinSeri = 0; poinKalah = 0; // Menang dihitung satu; tampilannya memakai jumlah menang dibanding total main.
                        menggunakanSeri = false; pilihanValid = true; // Tolak seri dan tandai input berhasil dikenali.
                    } // Selesai mengatur Persentase Kemenangan.
                    break; // Keluar dari pemetaan basket.

                case "Bola Voli": // Pemetaan ini hanya berlaku untuk bola voli.
                    if (pilihanRegulasi == 1) // Cek sistem poin yang bergantung pada skor set.
                    { // Awal pengaturan Poin Berdasarkan Set.
                        jenisRegulasi = 8; // Simpan ID yang dipakai HitungPoinMenang untuk menghitung poin set.
                        namaRegulasi = "Poin Berdasarkan Set"; // Simpan label untuk layar.
                        poinMenang = 0; poinSeri = 0; poinKalah = 0; // Nilai umum tidak dipakai karena poin ditentukan khusus dari skor set.
                        menggunakanSeri = false; pilihanValid = true; // Set tidak boleh berakhir seri dan pilihan dinyatakan valid.
                    } // Selesai mengatur Poin Berdasarkan Set.
                    else if (pilihanRegulasi == 2) // Kalau bukan opsi 1, cek Kemenangan Sederhana.
                    { // Awal pengaturan Kemenangan Sederhana.
                        jenisRegulasi = 9; // Simpan ID regulasi Kemenangan Sederhana.
                        namaRegulasi = "Kemenangan Sederhana"; // Simpan nama regulasi.
                        poinMenang = 2; poinSeri = 0; poinKalah = 0; // Tim menang mendapat 2 poin, sedangkan kalah tidak mendapat poin.
                        menggunakanSeri = false; pilihanValid = true; // Hasil seri ditolak dan pilihan ini ditandai valid.
                    } // Selesai mengatur Kemenangan Sederhana.
                    break; // Keluar dari pemetaan bola voli.

                case "Bulu Tangkis Beregu": // Pemetaan ini hanya berlaku untuk bulu tangkis beregu.
                    if (pilihanRegulasi == 1) // Cek apakah pengguna memilih penilaian berdasarkan hasil pertemuan.
                    { // Awal pengaturan Kemenangan Pertemuan.
                        jenisRegulasi = 10; // Simpan ID unik untuk regulasi kemenangan pertemuan.
                        namaRegulasi = "Kemenangan Pertemuan"; // Simpan nama yang akan ditampilkan.
                        poinMenang = 2; poinSeri = 0; poinKalah = 0; // Poin diberikan berdasarkan tim yang menang keseluruhan.
                        menggunakanSeri = false; pilihanValid = true; // Pertemuan tidak boleh seri dan pilihan sudah valid.
                    } // Selesai mengatur Kemenangan Pertemuan.
                    else if (pilihanRegulasi == 2) // Kalau bukan opsi 1, cek penghitungan poin partai individu.
                    { // Awal pengaturan Poin Pertandingan Individu.
                        jenisRegulasi = 11; // Simpan ID agar perhitungan skor partai memakai aturan khusus.
                        namaRegulasi = "Poin Pertandingan Individu"; // Simpan nama regulasi untuk ditampilkan.
                        poinMenang = 1; poinSeri = 0; poinKalah = 0; // Poin umum diset satu, sedangkan jumlah partai dihitung dari skor.
                        menggunakanSeri = false; pilihanValid = true; // Pertemuan tidak boleh seri dan input dinyatakan valid.
                    } // Selesai mengatur Poin Pertandingan Individu.
                    break; // Keluar dari pemetaan bulu tangkis.
            } // Selesai mengubah nomor pilihan menjadi konfigurasi regulasi.

            if (pilihanValid == false) // Periksa apakah semua cabang di atas gagal mencocokkan nomor pilihan.
            { // Awal penanganan pilihan yang tidak dikenal.
                Console.WriteLine("Pilihan regulasi tidak valid!"); // Beri tahu pengguna agar tahu kenapa diminta mengulang.
                Console.ReadKey(); // Tahan layar sebentar supaya pesan sempat dibaca sebelum menu ditampilkan ulang.
            } // Selesai memberi umpan balik untuk pilihan salah.
        } while (pilihanValid == false); // Ulangi hanya saat pilihan belum valid; berhenti setelah konfigurasi berhasil diisi.
    } // Selesai memilih dan menyimpan regulasi turnamen.


    // ==============================
    // INPUT DAFTAR TIM
    // ==============================
    // Jembatan tahap: di sini identitas peserta dimasukkan setelah regulasi turnamen siap.
    // Fungsinya: menerima 3-20 nama tim dan menolak nama kosong atau nama duplikat.
    // Harapan outputnya: setiap tim punya nama yang bisa dipakai saat input dan rekap pertandingan.

    // Memasukkan 3 sampai 20 nama tim dan mencegah nama kosong atau duplikat.
    static void InputDaftarTim() // Method ini mengisi jumlah dan nama tim sebelum pertandingan boleh dimasukkan.
    { // Mulai method input peserta turnamen.
        do // Ulangi pertanyaan jumlah tim sampai nilainya berada dalam kapasitas array.
        { // Awal satu putaran input jumlah tim.
            Console.Clear(); // Bersihkan tampilan supaya instruksi jumlah tim terlihat jelas.
            Console.WriteLine("================================"); // Cetak batas atas judul.
            Console.WriteLine("         INPUT JUMLAH TIM"); // Beri tahu pengguna bahwa program sedang meminta jumlah peserta.
            Console.WriteLine("================================"); // Tutup judul menu.
            Console.Write("Masukkan jumlah tim (3-20): "); // Batas 3-20 mengikuti aturan program dan kapasitas array namaTim.

            if (!int.TryParse(Console.ReadLine(), out jumlahTim)) // Coba ubah input ke angka dan langsung simpan ke jumlahTim.
            { // Jalankan jika input bukan bilangan bulat yang bisa dibaca.
                jumlahTim = -1; // Pakai nilai di luar batas agar kondisi validasi pasti meminta input ulang.
            } // Selesai menangani jumlah tim yang bukan angka.

            if (jumlahTim < 3 || jumlahTim > 20) // Tolak jumlah di bawah minimum atau melebihi 20 slot array.
            { // Awal pesan untuk jumlah tim di luar batas.
                Console.WriteLine("Jumlah tim harus antara 3 sampai 20!"); // Jelaskan batas yang harus dipenuhi pengguna.
                Console.ReadKey(); // Beri waktu untuk membaca pesan sebelum pertanyaan muncul kembali.
            } // Selesai menampilkan pesan jumlah tim yang tidak valid.
        } while (jumlahTim < 3 || jumlahTim > 20); // Ulangi selama jumlah belum masuk rentang yang diperbolehkan.

        for (int i = 0; i < jumlahTim; i++) // Ulangi sebanyak tim yang sudah diminta; i juga menjadi indeks array.
        { // Awal proses memasukkan satu nama tim pada indeks i.
            bool namaTidakValid; // Penanda untuk mengulang nama yang kosong atau sudah pernah dipakai.

            do // Ulangi input nama sampai nama untuk indeks ini lolos semua pemeriksaan.
            { // Awal satu putaran pemeriksaan nama tim.
                namaTidakValid = false; // Mulai dengan asumsi nama valid, lalu ubah jika ada masalah.
                Console.Write($"Masukkan nama tim ke-{i + 1}: "); // Tampilkan nomor manusiawi mulai dari 1 walau indeks array mulai 0.
                namaTim[i] = Console.ReadLine(); // Baca teks pengguna dan simpan sementara pada slot tim yang sedang diisi.

                if (namaTim[i] == null || namaTim[i].Trim() == "") // Tolak input akhir/null atau teks yang hanya berisi spasi.
                { // Awal penanganan nama kosong.
                    Console.WriteLine("Nama tim tidak boleh kosong!"); // Beri tahu alasan nama harus dimasukkan.
                    namaTidakValid = true; // Aktifkan pengulangan supaya slot ini tidak dibiarkan tanpa nama.
                } // Selesai menangani nama kosong.
                else // Jalankan pengecekan duplikat hanya setelah nama terbukti berisi karakter.
                { // Awal normalisasi dan pemeriksaan nama yang terisi.
                    namaTim[i] = namaTim[i].Trim(); // Buang spasi di awal/akhir agar "Tim A" dan " Tim A " tidak dianggap berbeda.

                    for (int j = 0; j < i; j++) // Cek hanya slot sebelumnya karena slot setelah i belum diisi.
                    { // Awal membandingkan nama saat ini dengan nama yang sudah masuk.
                        if (namaTim[i].ToLower() == namaTim[j].ToLower()) // Samakan huruf besar-kecil sebelum membandingkan nama.
                        { // Awal penanganan nama duplikat.
                            Console.WriteLine("Nama tim sudah digunakan!"); // Beri tahu bahwa nama ini sudah menjadi milik tim lain.
                            namaTidakValid = true; // Minta pengguna memilih nama lain sebelum lanjut ke tim berikutnya.
                            break; // Hentikan cek nama lama karena satu duplikat saja sudah cukup untuk menolak nama ini.
                        } // Selesai menangani satu nama yang sama.
                    } // Selesai membandingkan nama dengan semua tim yang lebih dulu dimasukkan.
                } // Selesai memeriksa nama kosong atau nama terisi.
            } while (namaTidakValid); // Ulangi nama tim yang sama sampai lolos; jangan maju ke indeks selanjutnya dulu.
        } // Selesai mengisi nama untuk seluruh tim.
    } // Selesai menyiapkan daftar peserta turnamen.


    // ==============================
    // TAHAP 4 - INPUT PERTANDINGAN
    // ==============================
    // Nah, tahap ini mencatat satu hasil pertandingan ke data turnamen.
    // Fungsinya: memvalidasi tim dan skor, termasuk aturan seri serta format skor cabang tertentu.
    // Harapan outputnya: hasil tersimpan, ditampilkan kembali, lalu otomatis disimpan ke file.

    // Memasukkan dua tim, skor, dan pemenang penalti jika diperlukan.
    static void InputPertandingan() // Method ini mencatat satu pertandingan setelah tim dan hasilnya lolos validasi.
    { // Mulai alur input pertandingan.
        Console.Clear(); // Bersihkan layar supaya formulir input tidak bercampur dengan menu sebelumnya.
        Console.WriteLine("================================"); // Cetak batas atas judul.
        Console.WriteLine("       INPUT PERTANDINGAN"); // Beri konteks bahwa pengguna sedang memasukkan hasil.
        Console.WriteLine("================================"); // Tutup judul sebelum menampilkan daftar tim.

        if (jumlahTim == 0) // Pastikan turnamen sudah memiliki tim sebelum pilihan lawan diminta.
        { // Awal penanganan kalau turnamen belum dibuat.
            Console.WriteLine("Belum ada turnamen yang dibuat!"); // Jelaskan kenapa input pertandingan belum bisa dilanjutkan.
            Console.ReadKey(); // Tahan pesan supaya pengguna sempat membaca.
            return; // Keluar agar kode tidak mencoba mengakses nama tim yang belum ada.
        } // Selesai memeriksa keberadaan tim.

        if (jumlahPertandingan >= 200) // Cek batas array sebelum menambah baris pertandingan baru.
        { // Awal penanganan kalau kapasitas maksimal telah tercapai.
            Console.WriteLine("Kapasitas pertandingan sudah penuh!"); // Beri tahu pengguna bahwa 200 baris sudah terpakai.
            Console.ReadKey(); // Tahan pesan sebelum kembali ke menu.
            return; // Hindari akses indeks di luar batas array dataPertandingan.
        } // Selesai memeriksa kapasitas pertandingan.

        Console.WriteLine("DAFTAR TIM"); // Beri judul untuk daftar pilihan peserta.
        for (int i = 0; i < jumlahTim; i++) // Telusuri hanya indeks tim yang terisi.
        { // Awal menampilkan satu tim.
            Console.WriteLine($"{i + 1}. {namaTim[i]}"); // Tampilkan nomor 1-based agar mudah dipilih, lalu nama dari indeks i.
        } // Selesai menampilkan semua tim.

        int pilihanTim1; // Menampung nomor tim pertama seperti yang dipilih pengguna di layar.
        int pilihanTim2; // Menampung nomor tim kedua sebelum dikonversi ke indeks array.

        do // Ulangi pemilihan pertama sampai nomor berada dalam daftar tim.
        { // Awal satu putaran input tim pertama.
            Console.Write("Pilih nomor tim pertama: "); // Minta pengguna menentukan peserta pertama.
            if (!int.TryParse(Console.ReadLine(), out pilihanTim1)) // Coba ubah teks input menjadi angka.
            { // Jalankan kalau input bukan bilangan bulat.
                pilihanTim1 = 0; // Nol dipilih sebagai nilai penanda yang pasti tidak valid.
            } // Selesai menangani input nonangka.
            if (pilihanTim1 < 1 || pilihanTim1 > jumlahTim) // Tolak nomor di bawah 1 atau melebihi jumlah tim.
            { // Awal pesan pilihan pertama yang salah.
                Console.WriteLine("Nomor tim tidak valid!"); // Beri tahu pengguna agar memilih nomor yang benar.
            } // Selesai memeriksa rentang nomor tim pertama.
        } while (pilihanTim1 < 1 || pilihanTim1 > jumlahTim); // Minta ulang selama pilihan pertama belum sah.

        do // Ulangi pemilihan kedua sampai valid dan berbeda dari pilihan pertama.
        { // Awal satu putaran input tim lawan.
            Console.Write("Pilih nomor tim kedua: "); // Minta pengguna memilih lawan pertandingan.
            if (!int.TryParse(Console.ReadLine(), out pilihanTim2)) // Coba ubah jawaban kedua menjadi angka.
            { // Jalankan jika jawaban tidak bisa dibaca sebagai bilangan bulat.
                pilihanTim2 = 0; // Pakai nomor di luar rentang supaya pilihan ditolak.
            } // Selesai menangani input kedua yang bukan angka.
            if (pilihanTim2 < 1 || pilihanTim2 > jumlahTim) // Periksa bahwa nomor lawan benar-benar ada di daftar.
            { // Awal pesan nomor kedua yang tidak tersedia.
                Console.WriteLine("Nomor tim tidak valid!"); // Jelaskan bahwa nomor pilihan harus sesuai daftar tim.
            } // Selesai memeriksa batas nomor lawan.
            else if (pilihanTim1 == pilihanTim2) // Jika nomor kedua ada, pastikan bukan tim yang sama dengan pilihan pertama.
            { // Awal penolakan tim melawan dirinya sendiri.
                Console.WriteLine("Tim tidak boleh melawan dirinya sendiri!"); // Jelaskan aturan pasangan pertandingan.
            } // Selesai memeriksa nomor yang sama.
        } while (pilihanTim2 < 1 || pilihanTim2 > jumlahTim || pilihanTim1 == pilihanTim2); // Ulangi bila nomor invalid atau kedua tim sama.

        // Nomor menu dimulai dari 1, sedangkan posisi array dimulai dari 0.
        int tim1 = pilihanTim1 - 1; // Ubah nomor yang dilihat pengguna menjadi indeks array untuk tim pertama.
        int tim2 = pilihanTim2 - 1; // Ubah nomor tim kedua dengan aturan indeks yang sama.
        int skorTim1; // Menyimpan skor pertama setelah berhasil dibaca sebagai angka nonnegatif.
        int skorTim2; // Menyimpan skor tim kedua setelah validasi.
        // Sentinel -1 membedakan pertandingan biasa dari laga yang memiliki pemenang adu penalti.
        int pemenangPenalti = -1; // Mulai dengan asumsi laga ini belum menentukan pemenang melalui penalti.

        Console.WriteLine(); // Tambahkan jarak supaya nama pasangan mudah terlihat.
        Console.WriteLine($"{namaTim[tim1]} VS {namaTim[tim2]}"); // Ambil nama kedua tim dari indeks yang sudah divalidasi.

        do // Minta skor tim pertama sampai inputnya bisa dipakai.
        { // Awal putaran input skor pertama.
            Console.Write($"Masukkan skor {namaTim[tim1]}: "); // Sebutkan nama tim agar pengguna tidak tertukar memasukkan skor.
            if (!int.TryParse(Console.ReadLine(), out skorTim1)) // Coba parse teks skor pertama sebagai bilangan bulat.
            { // Jalankan saat input kosong atau bukan angka.
                skorTim1 = -1; // Gunakan nilai negatif agar masuk ke jalur validasi gagal.
            } // Selesai menangani kegagalan parse skor pertama.
            if (skorTim1 < 0) // Skor pertandingan tidak boleh negatif.
            { // Awal pesan penolakan skor pertama.
                Console.WriteLine("Skor harus berupa angka dan tidak boleh negatif!"); // Beri alasan dan format input yang benar.
            } // Selesai mengecek skor pertama.
        } while (skorTim1 < 0); // Ulangi sampai skor pertama minimal nol.

        bool skorValid = false; // Penanda untuk mengulang skor kedua sampai seluruh aturan hasil pertandingan terpenuhi.

        do // Skor kedua menentukan juga apakah aturan seri atau format skor khusus dilanggar.
        { // Awal putaran validasi skor kedua.
            Console.Write($"Masukkan skor {namaTim[tim2]}: "); // Minta skor tim lawan dengan menyebut nama timnya.
            if (!int.TryParse(Console.ReadLine(), out skorTim2)) // Coba parse teks skor lawan menjadi bilangan bulat.
            { // Jalankan jika input skor kedua tidak valid.
                skorTim2 = -1; // Jadikan negatif agar loop meminta input ulang.
            } // Selesai menangani input skor kedua yang gagal diparse.

            if (skorTim2 < 0) // Periksa parse dan nilai negatif sebelum aturan olahraga lainnya.
            { // Awal penolakan skor tidak valid.
                Console.WriteLine("Skor harus berupa angka dan tidak boleh negatif!"); // Tampilkan aturan dasar input skor.
            } // Selesai memeriksa skor negatif.
            // Untuk dua cabang ini skor menggambarkan set atau partai, jadi salah satu tim harus mencapai 3.
            else if (cabangOlahraga == "Bola Voli" && // Batasi pengecekan format set ini khusus untuk voli.
                     (skorTim1 > 3 || skorTim2 > 3 || // Skor tidak boleh melewati angka 3.
                     (skorTim1 != 3 && skorTim2 != 3) || skorTim1 == skorTim2)) // Harus ada skor 3 dan hasil tidak boleh seri.
            { // Awal penolakan skor set bola voli.
                Console.WriteLine("Skor voli harus 3-0, 3-1, 3-2, atau kebalikannya!"); // Beri contoh hasil yang bisa diterima.
            } // Selesai memeriksa format skor voli.
            else if (cabangOlahraga == "Bulu Tangkis Beregu" && // Terapkan format tiga partai untuk bulu tangkis beregu.
                     (skorTim1 > 3 || skorTim2 > 3 || // Tidak ada tim yang dapat menang lebih dari tiga partai di format ini.
                     (skorTim1 != 3 && skorTim2 != 3) || skorTim1 == skorTim2)) // Salah satu tim harus mendapat 3 dan tidak boleh seri.
            { // Awal penolakan hasil partai beregu yang tidak sesuai.
                Console.WriteLine("Skor beregu harus 3-0, 3-1, 3-2, atau kebalikannya!"); // Jelaskan format angka yang diminta.
            } // Selesai memeriksa skor bulu tangkis beregu.
            else if (cabangOlahraga == "Bola Basket" && skorTim1 == skorTim2) // Basket tidak boleh berakhir seri di program ini.
            { // Awal penolakan hasil seri basket.
                Console.WriteLine("Pertandingan bola basket tidak boleh seri!"); // Minta skor yang menunjukkan pemenang.
            } // Selesai menangani seri basket.
            else if (cabangOlahraga == "Futsal" && jenisRegulasi == 5 && skorTim1 == skorTim2) // Seri futsal hanya lanjut penalti pada regulasi nomor 5.
            { // Awal proses memilih pemenang adu penalti.
                Console.WriteLine("Skor seri akan dilanjutkan dengan adu penalti."); // Beri tahu bahwa skor sama bukan hasil akhir untuk aturan ini.
                Console.WriteLine("1. " + namaTim[tim1]); // Tampilkan tim pertama sebagai pilihan 1.
                Console.WriteLine("2. " + namaTim[tim2]); // Tampilkan tim kedua sebagai pilihan 2.
                int pilihanPenalti; // Menampung nomor tim yang menang adu penalti.
                do // Ulangi sampai pengguna memilih salah satu opsi yang tersedia.
                { // Awal putaran input pemenang penalti.
                    Console.Write("Pilih pemenang adu penalti: "); // Minta nomor opsi setelah skor waktu normal seri.
                    if (!int.TryParse(Console.ReadLine(), out pilihanPenalti)) // Coba ubah jawaban menjadi angka.
                    { // Jalankan jika jawaban bukan angka.
                        pilihanPenalti = 0; // Pilihan nol tidak ada sehingga akan ditolak oleh kondisi berikutnya.
                    } // Selesai menangani jawaban nonangka.
                    if (pilihanPenalti != 1 && pilihanPenalti != 2) // Hanya angka 1 atau 2 yang mewakili kedua peserta.
                    { // Awal pesan pilihan penalti salah.
                        Console.WriteLine("Pilihan hanya 1 atau 2!"); // Beritahu dua nilai yang bisa diterima.
                    } // Selesai memeriksa pilihan penalti.
                } while (pilihanPenalti != 1 && pilihanPenalti != 2); // Ulangi selama bukan 1 dan juga bukan 2.

                if (pilihanPenalti == 1) // Terjemahkan pilihan 1 ke indeks array tim pertama.
                { // Awal penyimpanan pemenang penalti pertama.
                    pemenangPenalti = tim1; // Simpan indeks array agar konsisten dengan data pertandingan lainnya.
                } // Selesai mencatat tim pertama sebagai pemenang.
                else // Karena loop hanya menerima 1/2, pilihan selain 1 pasti menunjuk tim kedua.
                { // Awal penyimpanan pemenang penalti kedua.
                    pemenangPenalti = tim2; // Simpan indeks array tim kedua sebagai pemenang penalti.
                } // Selesai mencatat tim kedua sebagai pemenang.
                skorValid = true; // Hasil seri ini sah karena pemenang penalti sudah tersimpan.
            } // Selesai menangani penalti futsal.
            else if (!menggunakanSeri && skorTim1 == skorTim2) // Tolak seri jika pengaturan regulasi menyatakan seri tidak boleh.
            { // Awal penolakan seri untuk regulasi nonseri.
                Console.WriteLine("Hasil seri tidak diperbolehkan!"); // Minta pengguna memasukkan skor yang menentukan pemenang.
            } // Selesai memberi tahu bahwa seri melanggar regulasi.
            else // Kalau tidak masuk salah satu kasus invalid, hasil sudah sesuai aturan aktif.
            { // Awal penetapan skor sebagai valid.
                skorValid = true; // Hentikan loop setelah skor kedua ini diterima.
            } // Selesai menerima hasil yang valid.
        } while (skorValid == false); // Ulangi skor tim kedua sampai aturan olahraga dan regulasi lolos.

        // Urutan kolom ini harus sama dengan definisi dataPertandingan dan cara baca saat hitung/muat data.
        dataPertandingan[jumlahPertandingan, 0] = tim1; // Kolom 0 menyimpan indeks tim pertama pada baris pertandingan baru.
        dataPertandingan[jumlahPertandingan, 1] = tim2; // Kolom 1 menyimpan indeks lawan agar pasangan dapat ditemukan kembali.
        dataPertandingan[jumlahPertandingan, 2] = skorTim1; // Kolom 2 menyimpan skor peserta pertama.
        dataPertandingan[jumlahPertandingan, 3] = skorTim2; // Kolom 3 menyimpan skor peserta kedua.
        dataPertandingan[jumlahPertandingan, 4] = pemenangPenalti; // Kolom 4 menyimpan pemenang penalti atau sentinel -1.
        jumlahPertandingan++; // Pindahkan penghitung ke slot kosong berikutnya setelah satu baris lengkap.

        Console.WriteLine(); // Pisahkan formulir dari ringkasan hasil.
        Console.WriteLine("HASIL PERTANDINGAN"); // Beri judul ringkasan yang baru dicatat.
        Console.WriteLine($"{namaTim[tim1]} {skorTim1} - {skorTim2} {namaTim[tim2]}"); // Cetak nama dan skor kedua tim dalam satu baris.
        if (pemenangPenalti != -1) // Tampilkan keterangan tambahan hanya jika sentinel sudah diganti indeks pemenang.
        { // Awal keterangan pemenang penalti.
            Console.WriteLine($"Pemenang adu penalti: {namaTim[pemenangPenalti]}"); // Ubah indeks pemenang menjadi nama tim untuk dibaca.
        } // Selesai menampilkan pemenang penalti jika tersedia.

        SimpanData(); // Tulis seluruh kondisi turnamen terbaru ke file agar hasil tidak hilang.
        Console.WriteLine("Data pertandingan otomatis disimpan."); // Beri konfirmasi setelah fungsi penyimpanan dipanggil.
        Console.WriteLine("Tekan tombol apa saja untuk kembali."); // Instruksikan jeda sebelum kembali ke menu.
        Console.ReadKey(); // Tunggu tombol agar ringkasan hasil sempat dibaca.
    } // Selesai mencatat pertandingan dan kembali ke menu sebelumnya.


    // ==============================
    // TAHAP 5 - MENGHITUNG STATISTIK
    // ==============================
    // Nah, tahap ini mengubah catatan pertandingan menjadi rekap per tim.
    // Fungsinya: menghitung ulang statistik dari data pertandingan yang tersimpan, bukan menambah hitungan lama.
    // Harapan outputnya: statistikTim berisi jumlah main, hasil, skor, selisih, dan poin terbaru.

    // Menghitung jumlah pertandingan, hasil, skor, selisih, dan poin setiap tim.
    static void HitungStatistik() // Method ini membangun ulang seluruh rekap dari daftar pertandingan yang tercatat.
    { // Mulai proses menghitung statistik turnamen.
        // Kosongkan dulu rekap supaya method aman dipanggil berkali-kali tanpa menambahkan hitungan lama.
        for (int i = 0; i < jumlahTim; i++) // Berjalan hanya pada baris tim yang sedang dipakai.
        { // Awal pembersihan statistik satu tim.
            for (int j = 0; j < 9; j++) // Menjangkau sembilan kolom statistik, dari jumlah main sampai peringkat.
            { // Awal mengosongkan satu nilai statistik.
                statistikTim[i, j] = 0; // Atur nilai lama menjadi nol sebelum hasil dihitung dari awal.
            } // Semua kolom milik tim ke-i sudah bersih.
        } // Semua baris tim aktif sudah dikosongkan.

        for (int i = 0; i < jumlahPertandingan; i++) // Baca setiap pertandingan satu per satu berdasarkan urutan input.
        { // Awal memproses satu baris pertandingan.
            int tim1 = dataPertandingan[i, 0]; // Ambil indeks array tim pertama dari kolom 0.
            int tim2 = dataPertandingan[i, 1]; // Ambil indeks lawannya dari kolom 1.
            int skorTim1 = dataPertandingan[i, 2]; // Ambil skor tim pertama dari kolom 2.
            int skorTim2 = dataPertandingan[i, 3]; // Ambil skor tim kedua dari kolom 3.
            int pemenangPenalti = dataPertandingan[i, 4]; // Ambil indeks pemenang penalti atau -1 jika tidak ada.

            statistikTim[tim1, 0]++; // Tambahkan satu penampilan untuk tim pertama pada kolom jumlah pertandingan.
            statistikTim[tim2, 0]++; // Tambahkan satu penampilan juga untuk tim kedua.

            if (skorTim1 > skorTim2) // Tentukan hasil normal ketika skor tim pertama lebih tinggi.
            { // Awal pencatatan kemenangan tim pertama.
                statistikTim[tim1, 1]++; // Tambahkan satu kemenangan tim pertama.
                statistikTim[tim2, 3]++; // Tambahkan satu kekalahan tim kedua.
                HitungPoinMenang(tim1, tim2, skorTim1, skorTim2); // Delegasikan nilai poin karena tiap regulasi/cabang bisa berbeda.
            } // Selesai mengolah kemenangan tim pertama.
            else if (skorTim1 < skorTim2) // Jika bukan tim pertama, cek apakah tim kedua yang skornya lebih tinggi.
            { // Awal pencatatan kemenangan tim kedua.
                statistikTim[tim2, 1]++; // Tambahkan satu kemenangan untuk tim kedua.
                statistikTim[tim1, 3]++; // Tambahkan satu kekalahan untuk tim pertama.
                HitungPoinMenang(tim2, tim1, skorTim2, skorTim1); // Kirim pemenang dan pihak kalah dalam urutan yang sesuai.
            } // Selesai mengolah kemenangan tim kedua.
            else if (pemenangPenalti != -1 && cabangOlahraga == "Futsal" && jenisRegulasi == 5) // Skor sama tetapi pemenang ditentukan penalti di regulasi futsal khusus.
            { // Awal pencatatan hasil seri yang diputuskan lewat penalti.
                if (pemenangPenalti == tim1) // Periksa apakah indeks pemenang penalti sama dengan tim pertama.
                { // Awal mencatat tim pertama lolos sebagai pemenang penalti.
                    statistikTim[tim1, 1]++; // Penalti menentukan kemenangan tim pertama di kolom menang.
                    statistikTim[tim2, 3]++; // Tim kedua dicatat kalah karena kalah adu penalti.
                    statistikTim[tim1, 7] += 2; // Tambahkan dua poin untuk pemenang dalam aturan ini.
                    statistikTim[tim2, 7] += 1; // Tambahkan satu poin untuk tim yang kalah penalti.
                } // Selesai mencatat pemenang penalti tim pertama.
                else // Jika bukan tim pertama, data menyatakan tim kedua menang penalti.
                { // Awal mencatat tim kedua lolos sebagai pemenang penalti.
                    statistikTim[tim2, 1]++; // Tambahkan satu kemenangan untuk tim kedua.
                    statistikTim[tim1, 3]++; // Tambahkan satu kekalahan untuk tim pertama.
                    statistikTim[tim2, 7] += 2; // Pemenang penalti memperoleh dua poin.
                    statistikTim[tim1, 7] += 1; // Pihak yang kalah penalti memperoleh satu poin.
                } // Selesai mencatat pemenang penalti tim kedua.
            } // Selesai mengolah kemenangan yang ditentukan melalui adu penalti.
            else // Jika skor sama dan bukan seri penalti, pertandingan dihitung sebagai hasil seri.
            { // Awal mengolah hasil seri biasa.
                statistikTim[tim1, 2]++; // Tambahkan satu seri untuk tim pertama pada kolom 2.
                statistikTim[tim2, 2]++; // Tambahkan satu seri untuk tim kedua.
                statistikTim[tim1, 7] += poinSeri; // Tambahkan poin seri sesuai regulasi aktif ke tim pertama.
                statistikTim[tim2, 7] += poinSeri; // Berikan nilai poin seri yang sama kepada tim kedua.
            } // Selesai mengolah hasil seri.

            statistikTim[tim1, 4] += skorTim1; // Akumulasikan skor yang dicetak tim pertama.
            statistikTim[tim1, 5] += skorTim2; // Akumulasikan skor yang kemasukan tim pertama.
            statistikTim[tim2, 4] += skorTim2; // Akumulasikan skor yang dicetak tim kedua.
            statistikTim[tim2, 5] += skorTim1; // Akumulasikan skor yang kemasukan tim kedua.
        } // Selesai memproses semua data pertandingan.

        for (int i = 0; i < jumlahTim; i++) // Hitung selisih skor untuk masing-masing tim.
        { // Awal menghitung selisih satu tim.
            statistikTim[i, 6] = statistikTim[i, 4] - statistikTim[i, 5]; // Selisih = skor memasukkan dikurangi skor kemasukan.
        } // Semua tim aktif sudah memiliki selisih skor terbaru.
    } // Selesai membangun statistik dari seluruh pertandingan.


    // Method bantuan untuk menghitung poin pemenang sesuai regulasi cabang olahraga.
    // Parameter timMenang/timKalah sudah ditentukan dari skor; beberapa regulasi juga memakai skor set/partai.
    static void HitungPoinMenang(int timMenang, int timKalah, int skorMenang, int skorKalah) // Parameternya memuat indeks dan skor agar aturan khusus bisa menghitung poin.
    { // Mulai menentukan poin untuk satu hasil yang punya pemenang berdasarkan skor.
        if (cabangOlahraga == "Bola Voli" && jenisRegulasi == 8) // Regulasi voli ini memberi nilai menurut jumlah set yang dimenangkan.
        { // Awal penghitungan poin khusus voli.
            if (skorKalah == 2) // Skor 3-2 berarti pertandingan berlangsung lima set dan lawan juga mendapat nilai.
            { // Awal pembagian poin untuk hasil ketat 3-2.
                statistikTim[timMenang, 7] += 2; // Pemenang mendapat dua poin pada hasil 3-2.
                statistikTim[timKalah, 7] += 1; // Tim yang kalah 2-3 mendapat satu poin.
            } // Selesai menangani pertandingan 3-2.
            else // Kemenangan 3-0 atau 3-1 masuk ke aturan ini.
            { // Awal pemberian poin untuk kemenangan selain 3-2.
                statistikTim[timMenang, 7] += 3; // Tambahkan tiga poin untuk pemenang.
            } // Selesai menghitung poin kemenangan voli.
        } // Selesai cabang aturan voli.
        else if (cabangOlahraga == "Bulu Tangkis Beregu" && jenisRegulasi == 11) // Regulasi ini menjumlahkan jumlah partai individu yang dimenangi.
        { // Awal penghitungan poin berdasarkan partai beregu.
            statistikTim[timMenang, 7] += skorMenang; // Tambahkan jumlah partai pemenang sebagai poin tim.
            statistikTim[timKalah, 7] += skorKalah; // Tim yang kalah tetap mendapat poin dari partai yang dimenangkannya.
        } // Selesai aturan bulu tangkis beregu.
        else if (cabangOlahraga == "Bola Basket" && jenisRegulasi == 7) // Regulasi persentase memakai jumlah menang, bukan total poin liga.
        { // Awal penghitungan poin/rekap basket persentase.
            statistikTim[timMenang, 7] += 1; // Simpan satu kemenangan sebagai hitungan poin internal untuk statistik.
        } // Selesai aturan basket persentase.
        else // Cabang dan regulasi lain memakai konfigurasi poin menang/kalah yang sudah dipilih.
        { // Awal pemakaian nilai poin umum.
            statistikTim[timMenang, 7] += poinMenang; // Tambahkan jatah poin menang ke tim pemenang.
            statistikTim[timKalah, 7] += poinKalah; // Tambahkan jatah poin kalah jika regulasi memberikannya.
        } // Selesai penghitungan poin umum.
    } // Selesai mengatur poin untuk hasil pertandingan yang memiliki pemenang.


    // ==============================
    // TAHAP 6 - MENAMPILKAN KLASEMEN
    // ==============================
    // Nah, tahap ini menyajikan rekap dalam urutan peringkat.
    // Fungsinya: hitung ulang statistik, urutkan tim berdasarkan aturan regulasi, lalu tampilkan tabel.
    // Harapan outputnya: tabel klasemen sesuai cabang olahraga dan regulasi yang aktif.

    // Menampilkan data statistik tim setelah dihitung dan diurutkan.
    static void TampilkanKlasemen() // Menyiapkan statistik terbaru dan mencetak klasemen sesuai aturan turnamen.
    { // Mulai tampilan halaman klasemen.
        Console.Clear(); // Bersihkan tampilan menu sebelumnya.

        if (jumlahTim == 0) // Tanpa tim, tidak ada baris yang bisa dihitung atau ditampilkan.
        { // Awal penanganan turnamen kosong.
            Console.WriteLine("Belum ada turnamen yang dibuat!"); // Jelaskan alasan klasemen belum tersedia.
            Console.ReadKey(); // Tahan pesan agar sempat dibaca.
            return; // Kembali tanpa menjalankan proses hitung dan urut.
        } // Selesai memeriksa ketersediaan tim.

        HitungStatistik(); // Bangun ulang statistik dari pertandingan supaya nilai yang ditampilkan selalu terbaru.
        UrutkanKlasemen(); // Salin lalu urutkan tim berdasarkan aturan peringkat yang aktif.

        Console.WriteLine("================================================================================================================"); // Garis pembatas atas tabel.
        Console.WriteLine("                                                TABEL KLASEMEN"); // Judul utama tabel.
        Console.WriteLine("================================================================================================================"); // Tutup area judul.
        Console.WriteLine($"Cabang Olahraga : {cabangOlahraga}"); // Tampilkan cabang yang menjadi konteks klasemen.
        Console.WriteLine($"Regulasi        : {namaRegulasi}"); // Tampilkan aturan peringkat yang sedang digunakan.
        Console.WriteLine("----------------------------------------------------------------------------------------------------------------"); // Pisahkan informasi turnamen dari kolom tabel.

        if (cabangOlahraga == "Bola Basket" && jenisRegulasi == 7) // Format kolom basket persentase berbeda karena seri/poin liga tidak digunakan.
        { // Awal judul kolom untuk basket.
            Console.WriteLine("Peringkat\tTim\t\tJumlah Pertandingan\tMenang\tKalah\tSkor Memasukkan\tSkor Kemasukan\tSelisih Skor\tPersentase Kemenangan"); // Tampilkan kolom yang dipakai dalam regulasi basket ini.
        } // Selesai menampilkan format khusus basket.
        else // Cabang dan regulasi lain menampilkan kolom poin serta jumlah seri.
        { // Awal judul kolom umum.
            Console.WriteLine("Peringkat\tTim\t\tJumlah Pertandingan\tMenang\tSeri\tKalah\tSkor Memasukkan\tSkor Kemasukan\tSelisih Skor\tPoin"); // Tampilkan semua statistik klasemen umum.
        } // Selesai memilih format judul tabel.

        Console.WriteLine("----------------------------------------------------------------------------------------------------------------"); // Buat pemisah antara judul kolom dan data.

        for (int i = 0; i < jumlahTim; i++) // Cetak satu baris untuk tiap tim yang terdaftar.
        { // Awal menampilkan satu tim dalam klasemen.
            if (cabangOlahraga == "Bola Basket" && jenisRegulasi == 7) // Periksa lagi apakah format persentase basket yang harus ditampilkan.
            { // Awal pencetakan baris basket.
                double persentase = 0; // Nilai awal menghindari pembagian sebelum jumlah pertandingan diperiksa.

                if (statistikTimUrut[i, 0] > 0) // Hanya hitung rasio jika tim sudah bermain minimal sekali.
                { // Awal menghitung persentase kemenangan.
                    persentase = (double)statistikTimUrut[i, 1] / statistikTimUrut[i, 0] * 100; // Ubah jumlah menang/jumlah main menjadi persen.
                } // Jika belum bermain, persentase tetap 0 dan tidak terjadi pembagian nol.

                Console.WriteLine($"{statistikTimUrut[i, 8]}\t\t{namaTimUrut[i]}\t\t{statistikTimUrut[i, 0]}\t\t\t{statistikTimUrut[i, 1]}\t{statistikTimUrut[i, 3]}\t{statistikTimUrut[i, 4]}\t\t{statistikTimUrut[i, 5]}\t\t{statistikTimUrut[i, 6]}\t\t{persentase:F2}%"); // Cetak peringkat, rekap basket, dan persen dengan dua angka desimal.
            } // Selesai mencetak baris basket.
            else // Gunakan semua kolom statistik pada regulasi lain.
            { // Awal pencetakan baris klasemen umum.
                Console.WriteLine($"{statistikTimUrut[i, 8]}\t\t{namaTimUrut[i]}\t\t{statistikTimUrut[i, 0]}\t\t\t{statistikTimUrut[i, 1]}\t{statistikTimUrut[i, 2]}\t{statistikTimUrut[i, 3]}\t{statistikTimUrut[i, 4]}\t\t{statistikTimUrut[i, 5]}\t\t{statistikTimUrut[i, 6]}\t\t{statistikTimUrut[i, 7]}"); // Tampilkan nomor urut dan kolom main, hasil, skor, selisih, serta poin.
            } // Selesai mencetak baris umum.
        } // Semua tim aktif sudah ditampilkan.

        Console.WriteLine("================================================================================================================"); // Tutup batas bawah tabel.
        if (cabangOlahraga == "Bola Voli") // Istilah skor untuk voli berarti set, bukan total angka bola.
        { // Awal keterangan khusus voli.
            Console.WriteLine("Skor Memasukkan dan Skor Kemasukan menunjukkan jumlah set yang dimenangkan dan dilepaskan."); // Bantu pengguna menafsirkan statistik voli.
        } // Selesai keterangan voli.
        else if (cabangOlahraga == "Bulu Tangkis Beregu") // Istilah skor beregu juga mewakili partai yang dimenangi.
        { // Awal keterangan bulu tangkis beregu.
            Console.WriteLine("Skor Memasukkan dan Skor Kemasukan menunjukkan jumlah partai yang dimenangkan dan dilepaskan."); // Jelaskan arti skor di format beregu.
        } // Selesai keterangan bulu tangkis.
        else // Olahraga lain menyimpan jumlah angka gol atau poin pertandingan.
        { // Awal keterangan skor umum.
            Console.WriteLine("Skor Memasukkan dan Skor Kemasukan menunjukkan total skor pertandingan."); // Jelaskan cara membaca agregat skor.
        } // Selesai memilih keterangan skor.

        Console.WriteLine("Tekan tombol apa saja untuk kembali."); // Instruksikan cara meninggalkan layar klasemen.
        Console.ReadKey(); // Tunggu tombol supaya tabel tidak langsung hilang.
    } // Selesai menampilkan klasemen.


    // Mengurutkan klasemen menggunakan Bubble Sort berdasarkan poin dan kriteria berikutnya.
    // Nama dan statistik disalin dulu supaya pengurutan tampilan tidak mengubah urutan data asli tim.
    static void UrutkanKlasemen() // Bubble Sort mengatur salinan tim menurut kriteria regulasi tanpa mengubah data asli.
    { // Mulai menyiapkan dan menyusun urutan klasemen.
        for (int i = 0; i < jumlahTim; i++) // Salin semua tim aktif ke array khusus tampilan.
        { // Awal menyalin satu baris tim.
            namaTimUrut[i] = namaTim[i]; // Simpan nama asli pada posisi sementara yang sama sebelum pengurutan.

            for (int j = 0; j < 9; j++) // Salin setiap kolom statistik agar seluruh rekap ikut berpindah bersama tim.
            { // Awal menyalin satu kolom statistik.
                statistikTimUrut[i, j] = statistikTim[i, j]; // Gandakan statistik ke array urut, bukan mengubah rekap asli.
            } // Semua kolom statistik tim ke-i sudah tersalin.
        } // Nama dan rekap semua tim kini punya salinan untuk diurutkan.

        for (int i = 0; i < jumlahTim - 1; i++) // Tiap putaran Bubble Sort membawa nilai yang lebih rendah ke bagian akhir.
        { // Awal satu putaran besar pengurutan.
            for (int j = 0; j < jumlahTim - 1 - i; j++) // Bandingkan pasangan bersebelahan yang belum menetap di akhir.
            { // Awal membandingkan dua tim bersebelahan.
                bool perluDitukar = false; // Anggap urutannya sudah benar sampai ada kriteria yang membuktikan sebaliknya.

                if (cabangOlahraga == "Bola Basket" && jenisRegulasi == 7) // Regulasi ini mengurutkan berdasarkan persentase menang, bukan total poin.
                { // Awal jalur khusus basket.
                    double persen1 = 0; // Siapkan persentase tim pertama; tetap nol jika belum bermain.
                    double persen2 = 0; // Siapkan persentase tim sesudahnya dengan nilai awal yang sama.

                    if (statistikTimUrut[j, 0] > 0) // Cegah pembagian nol dan hanya hitung tim yang punya laga.
                    { // Awal perhitungan persentase tim pertama.
                        persen1 = (double)statistikTimUrut[j, 1] / statistikTimUrut[j, 0]; // Bagi jumlah menang dengan jumlah laga.
                    } // Persen tim pertama siap atau tetap nol.
                    if (statistikTimUrut[j + 1, 0] > 0) // Periksa lawan berikutnya sebelum pembagian.
                    { // Awal perhitungan persentase tim kedua.
                        persen2 = (double)statistikTimUrut[j + 1, 1] / statistikTimUrut[j + 1, 0]; // Hitung rasio kemenangan tim kedua.
                    } // Persen tim kedua siap atau tetap nol.

                    if (persen1 < persen2) // Tim kedua harus lebih dulu jika persentase menangnya lebih tinggi.
                    { // Awal menandai pertukaran berdasarkan persentase.
                        perluDitukar = true; // Minta Bubble Sort menukar posisi kedua tim.
                    } // Selesai membandingkan persentase utama.
                    else if (persen1 == persen2 && statistikTimUrut[j, 6] < statistikTimUrut[j + 1, 6]) // Jika persen sama, selisih skor yang lebih baik menjadi pemutus.
                    { // Awal pemutus seri persentase menggunakan selisih.
                        perluDitukar = true; // Tim dengan selisih lebih baik dinaikkan ke posisi atas.
                    } // Selesai menentukan urutan basket.
                } // Selesai aturan khusus basket.
                else // Semua regulasi lain memakai poin sebagai pembanding pertama.
                { // Awal pengurutan berdasarkan poin.
                    // Poin jadi kriteria utama; jika sama, program memeriksa aturan pemecah seri.
                    if (statistikTimUrut[j, 7] < statistikTimUrut[j + 1, 7]) // Poin tim berikutnya lebih besar berarti kedua tim perlu ditukar.
                    { // Awal menandai pertukaran poin.
                        perluDitukar = true; // Pindahkan tim berpoin lebih besar ke kiri/posisi lebih tinggi.
                    } // Selesai membandingkan poin utama.
                    else if (statistikTimUrut[j, 7] == statistikTimUrut[j + 1, 7]) // Tie-breaker hanya dipakai jika poin keduanya sama.
                    { // Awal menerapkan pemutus seri.
                        bool menggunakanHeadToHead = // Simpan apakah tie-breaker pertemuan langsung berlaku.
                            cabangOlahraga == "Sepak Bola" && jenisRegulasi == 2; // Hanya Sepak Bola regulasi Head-to-Head yang memakai kriteria ini.
                        int hasilHeadToHead = 0; // Nol berarti hasil pertemuan belum menunjukkan salah satu tim lebih unggul.

                        if (menggunakanHeadToHead) // Jangan hitung pertemuan langsung untuk regulasi yang tidak memakainya.
                        { // Awal mencari hasil Head-to-Head kedua tim.
                            hasilHeadToHead = HasilHeadToHead(j, j + 1); // Bandingkan riwayat laga kedua nama tim yang sedang diuji.
                        } // Hasil pertemuan langsung sudah tersedia jika memang perlu.

                        if (menggunakanHeadToHead && hasilHeadToHead < 0) // Nilai negatif berarti tim berikutnya unggul dalam pertemuan langsung.
                        { // Awal mengutamakan tim yang unggul Head-to-Head.
                            perluDitukar = true; // Tukar posisi agar pemenang pertemuan langsung berada lebih tinggi.
                        } // Selesai memeriksa hasil Head-to-Head yang menentukan.
                        else if ((!menggunakanHeadToHead || hasilHeadToHead == 0) && // Selisih dipakai jika H2H tidak berlaku atau hasilnya tetap imbang.
                                 statistikTimUrut[j, 6] < statistikTimUrut[j + 1, 6]) // Tim berikutnya punya selisih skor yang lebih bagus.
                        { // Awal pemutus seri menggunakan selisih skor.
                            perluDitukar = true; // Naikkan tim yang selisih skornya lebih besar.
                        } // Selesai memeriksa selisih skor.
                        else if ((!menggunakanHeadToHead || hasilHeadToHead == 0) && // Kriteria berikut berlaku jika pertemuan langsung belum menentukan.
                                 statistikTimUrut[j, 6] == statistikTimUrut[j + 1, 6] && // Pastikan selisih skor juga sama.
                                 statistikTimUrut[j, 4] < statistikTimUrut[j + 1, 4]) // Jika selisih sama, bandingkan skor memasukkan.
                        { // Awal pemutus seri terakhir berdasarkan skor memasukkan.
                            perluDitukar = true; // Tim dengan skor memasukkan lebih besar ditempatkan lebih atas.
                        } // Selesai memeriksa skor memasukkan.
                    } // Selesai memilih tie-breaker ketika poin seri.
                } // Selesai memilih kriteria regulasi.

                if (perluDitukar) // Tukar hanya jika aturan di atas menemukan urutan pasangan terbalik.
                { // Awal pertukaran nama dan statistik dua tim.
                    string namaSementara = namaTimUrut[j]; // Simpan nama pertama sementara supaya tidak tertimpa.
                    namaTimUrut[j] = namaTimUrut[j + 1]; // Pindahkan nama tim kedua ke posisi pertama.
                    namaTimUrut[j + 1] = namaSementara; // Letakkan nama yang disimpan ke posisi kedua.

                    for (int k = 0; k < 9; k++) // Tukar seluruh statistik, bukan hanya nilai pembanding.
                    { // Awal pertukaran satu kolom statistik.
                        int statistikSementara = statistikTimUrut[j, k]; // Simpan nilai kolom milik baris pertama.
                        statistikTimUrut[j, k] = statistikTimUrut[j + 1, k]; // Geser nilai baris kedua ke baris pertama.
                        statistikTimUrut[j + 1, k] = statistikSementara; // Pindahkan nilai lama pertama ke baris kedua.
                    } // Nama dan semua kolom statistik kini tetap berpasangan.
                } // Selesai menukar pasangan jika memang diperlukan.
            } // Selesai membandingkan pasangan pada putaran ini.
        } // Selesai seluruh putaran Bubble Sort.

        for (int i = 0; i < jumlahTim; i++) // Setelah urutan final diketahui, isi nomor peringkat pada kolom 8.
        { // Awal memberi nomor posisi klasemen.
            statistikTimUrut[i, 8] = i + 1; // Indeks mulai dari nol, jadi peringkat tampilan dimulai dari satu.
        } // Semua tim sudah mendapat nomor peringkat.
    } // Selesai mengurutkan salinan klasemen.


    // Membandingkan hasil pertandingan langsung antara dua tim pada regulasi Head-to-Head.
    // Hasil 1 berarti tim di posisi pertama unggul dari semua pertemuan, -1 berarti tim kedua unggul,
    // dan 0 berarti poin pertemuan langsung mereka sama atau belum pernah bertemu.
    static int HasilHeadToHead(int posisi1, int posisi2) // Mengembalikan siapa yang unggul dari pertemuan langsung dua tim.
    { // Mulai menghitung hasil Head-to-Head.
        int indeksTim1 = CariIndeksTim(namaTimUrut[posisi1]); // Cari indeks asli tim dari nama pada posisi urutan pertama.
        int indeksTim2 = CariIndeksTim(namaTimUrut[posisi2]); // Cari indeks asli tim pembanding kedua.
        int poinTim1 = 0; // Akumulator poin laga langsung untuk tim pertama.
        int poinTim2 = 0; // Akumulator poin laga langsung untuk tim kedua.

        for (int i = 0; i < jumlahPertandingan; i++) // Telusuri semua pertandingan karena kedua tim mungkin bertemu lebih dari sekali.
        { // Awal memeriksa satu pertandingan.
            int tim1 = dataPertandingan[i, 0]; // Baca indeks peserta pertama pada baris pertandingan ini.
            int tim2 = dataPertandingan[i, 1]; // Baca indeks peserta kedua.
            int skor1 = dataPertandingan[i, 2]; // Baca skor peserta pertama.
            int skor2 = dataPertandingan[i, 3]; // Baca skor peserta kedua.

            if (tim1 == indeksTim1 && tim2 == indeksTim2) // Cocokkan jika pasangan tersimpan searah dengan urutan pembanding.
            { // Awal memproses laga searah.
                TambahkanPoinHeadToHead(skor1, skor2, ref poinTim1, ref poinTim2); // Tambahkan poin dengan sudut pandang tim pertama.
            } // Selesai memproses laga searah.
            else if (tim1 == indeksTim2 && tim2 == indeksTim1) // Cocokkan juga pasangan yang tersimpan dengan urutan terbalik.
            { // Awal memproses laga terbalik.
                TambahkanPoinHeadToHead(skor2, skor1, ref poinTim1, ref poinTim2); // Balik skor agar tim pembanding pertama tetap menjadi perspektif poinTim1.
            } // Selesai memproses laga terbalik.
        } // Seluruh pertemuan langsung sudah dijumlahkan.

        if (poinTim1 > poinTim2) return 1; // Kode 1 berarti tim posisi pertama unggul.
        if (poinTim1 < poinTim2) return -1; // Kode -1 berarti tim posisi kedua unggul.
        return 0; // Kode 0 berarti total poin H2H sama atau kedua tim belum pernah bertemu.
    } // Selesai menentukan hasil Head-to-Head.


    // Menghitung poin dari satu pertemuan langsung dengan sudut pandang tim pertama.
    static void TambahkanPoinHeadToHead(int skorTim1, int skorTim2, ref int poinTim1, ref int poinTim2) // Mengubah satu skor pertemuan menjadi tambahan poin langsung untuk kedua tim.
    { // Mulai mengolah satu hasil H2H.
        if (skorTim1 > skorTim2) // Periksa apakah tim pertama menang pada pertemuan ini.
        { // Awal pemberian poin untuk kemenangan tim pertama.
            poinTim1 += poinMenang; // Tambahkan aturan poin menang ke total H2H tim pertama.
            poinTim2 += poinKalah; // Tambahkan aturan poin kalah ke total H2H tim kedua.
        } // Selesai hasil menang tim pertama.
        else if (skorTim1 < skorTim2) // Jika skor pertama tidak besar, cek apakah tim kedua menang.
        { // Awal pemberian poin untuk kemenangan tim kedua.
            poinTim1 += poinKalah; // Tim pertama menerima nilai poin kalah.
            poinTim2 += poinMenang; // Tim kedua menerima nilai poin menang.
        } // Selesai hasil menang tim kedua.
        else // Skor sama berarti hasil pertemuan ini seri.
        { // Awal pemberian poin seri pada H2H.
            poinTim1 += poinSeri; // Tambahkan poin seri untuk tim pertama.
            poinTim2 += poinSeri; // Tambahkan poin seri untuk tim kedua.
        } // Selesai menangani satu hasil seri.
    } // Selesai memperbarui total poin pertemuan langsung.


    // Mencari posisi asli sebuah tim di dalam array namaTim.
    static int CariIndeksTim(string nama) // Mengambil posisi asli sebuah nama tim dari array utama.
    { // Mulai mencari nama tim.
        for (int i = 0; i < jumlahTim; i++) // Periksa semua nama yang memang terdaftar.
        { // Awal membandingkan satu nama.
            if (namaTim[i] == nama) // Cari kesamaan dengan nama yang diberikan.
            { // Awal nama ditemukan.
                return i; // Kembalikan indeks asli yang dipakai baris pertandingan.
            } // Selesai mengembalikan indeks saat cocok.
        } // Tidak ada tim yang cocok setelah seluruh array diperiksa.

        return -1; // Nilai penanda bahwa nama tidak ditemukan.
    } // Selesai pencarian indeks tim.


    // ==============================
    // FITUR TAMBAHAN - RIWAYAT PERTANDINGAN
    // ==============================
    // Jembatan tahap: setelah hasil dicatat, bagian ini membantu melihat kembali catatan mentahnya.
    // Fungsinya: menampilkan pertandingan sesuai urutan input, termasuk pemenang penalti bila ada.
    // Harapan outputnya: setiap hasil tampil tanpa diurutkan ulang seperti klasemen.

    // Menampilkan seluruh pertandingan yang sudah dimasukkan.
    static void TampilkanRiwayat() // Menampilkan catatan pertandingan sesuai urutan saat dimasukkan.
    { // Mulai membuka halaman riwayat.
        Console.Clear(); // Bersihkan layar sebelum menampilkan histori.
        Console.WriteLine("================================"); // Cetak batas atas judul.
        Console.WriteLine("       RIWAYAT PERTANDINGAN"); // Beri nama halaman yang sedang dibuka.
        Console.WriteLine("================================"); // Tutup judul.

        if (jumlahTim == 0 || jumlahPertandingan == 0) // Tidak ada hasil yang dapat dicetak jika tim atau pertandingan kosong.
        { // Awal penanganan riwayat kosong.
            Console.WriteLine("Belum ada pertandingan yang tercatat."); // Beri pesan pengganti tabel kosong.
        } // Selesai menampilkan pesan kosong.
        else // Jika ada hasil, cetak semua baris pertandingan yang tersimpan.
        { // Awal menelusuri riwayat pertandingan.
            for (int i = 0; i < jumlahPertandingan; i++) // Berjalan sesuai jumlah baris valid yang dipakai.
            { // Awal membaca satu pertandingan.
                int tim1 = dataPertandingan[i, 0]; // Ambil indeks tim pertama pada pertandingan ke-i.
                int tim2 = dataPertandingan[i, 1]; // Ambil indeks tim kedua.
                int skor1 = dataPertandingan[i, 2]; // Ambil skor tim pertama.
                int skor2 = dataPertandingan[i, 3]; // Ambil skor tim kedua.
                int pemenangPenalti = dataPertandingan[i, 4]; // Ambil indeks pemenang penalti atau sentinel -1.

                Console.WriteLine($"{i + 1}. {namaTim[tim1]} {skor1} - {skor2} {namaTim[tim2]}"); // Tampilkan nomor urut riwayat, nama, dan skor.

                if (pemenangPenalti != -1) // Riwayat penalti hanya ada jika kolomnya tidak lagi berisi sentinel.
                { // Awal menampilkan informasi penalti.
                    Console.WriteLine($"   Pemenang adu penalti: {namaTim[pemenangPenalti]}"); // Ubah indeks pemenang menjadi nama yang terbaca.
                } // Selesai menampilkan info penalti jika tersedia.
            } // Semua pertandingan yang tercatat sudah ditampilkan.
        } // Selesai menentukan apakah riwayat kosong atau berisi hasil.

        Console.WriteLine("================================"); // Cetak batas bawah halaman.
        Console.WriteLine("Tekan tombol apa saja untuk kembali."); // Instruksikan cara kembali ke menu.
        Console.ReadKey(); // Tahan layar sampai pengguna menekan tombol.
    } // Selesai menampilkan riwayat.


    // ==============================
    // FITUR TAMBAHAN - MENGUBAH REGULASI
    // ==============================
    // Jembatan tahap: data pertandingan tetap sama, tetapi aturan penilaian turnamen diganti.
    // Fungsinya: memperbarui pengaturan poin lalu menghitung ulang rekap dengan aturan baru.
    // Harapan outputnya: hasil pertandingan tetap tersimpan dan klasemen mengikuti regulasi baru.

    // Mengubah regulasi turnamen yang sedang berjalan tanpa menghapus hasil pertandingan.
    static void UbahRegulasi() // Mengganti aturan turnamen yang sudah berjalan tanpa menghapus hasilnya.
    { // Mulai halaman perubahan regulasi.
        Console.Clear(); // Bersihkan layar supaya informasi perubahan terlihat jelas.

        if (jumlahTim == 0) // Regulasi hanya bisa diubah kalau sebuah turnamen sudah ada.
        { // Awal pemeriksaan turnamen kosong.
            Console.WriteLine("Belum ada turnamen yang dibuat!"); // Sampaikan alasan fitur belum bisa digunakan.
            Console.ReadKey(); // Tahan pesan sampai dibaca.
            return; // Kembali tanpa mengubah apa pun.
        } // Selesai memeriksa keberadaan turnamen.

        Console.WriteLine("================================"); // Cetak batas atas judul.
        Console.WriteLine("           UBAH REGULASI"); // Beri tahu pengguna bahwa ia masuk ke pengaturan regulasi.
        Console.WriteLine("================================"); // Tutup judul.
        Console.WriteLine($"Cabang olahraga saat ini: {cabangOlahraga}"); // Tampilkan cabang aktif sebagai konteks pemilihan.
        Console.WriteLine($"Regulasi saat ini       : {namaRegulasi}"); // Tampilkan aturan lama sebelum diganti.
        Console.WriteLine("================================"); // Pisahkan informasi lama dari proses pilihan.

        PilihRegulasi(); // Jalankan ulang pemilihan yang sesuai cabang olahraga aktif.
        HitungStatistik(); // Hitung ulang rekap karena pembagian poin mungkin berubah.
        SimpanData(); // Simpan pilihan regulasi dan data turnamen ke file.

        Console.WriteLine("Regulasi berhasil diubah."); // Beri konfirmasi perubahan.
        Console.WriteLine("Klasemen akan dihitung ulang menggunakan regulasi baru."); // Jelaskan dampaknya ke peringkat.
        Console.ReadKey(); // Tahan konfirmasi sebelum kembali ke menu.
    } // Selesai mengubah regulasi.


    // ==============================
    // FITUR TAMBAHAN - MEMBANDINGKAN REGULASI
    // ==============================
    // Jembatan tahap: fitur ini membuat simulasi beberapa aturan memakai hasil pertandingan yang sama.
    // Fungsinya: membantu melihat perbedaan poin tanpa mengganti regulasi aktif turnamen.
    // Harapan outputnya: rekap tiap pilihan tampil, lalu pengaturan awal dipulihkan.

    // Menampilkan simulasi poin dari dua pilihan regulasi untuk cabang olahraga aktif.
    static void BandingkanRegulasi() // Menjalankan perbandingan hitungan memakai hasil yang sama dan beberapa aturan berbeda.
    { // Mulai halaman simulasi regulasi.
        Console.Clear(); // Bersihkan layar sebelum hasil perbandingan dicetak.

        if (jumlahTim == 0) // Perbandingan tidak bermakna kalau belum ada tim.
        { // Awal penanganan turnamen kosong.
            Console.WriteLine("Belum ada turnamen yang dibuat!"); // Beri tahu pengguna kenapa belum bisa membandingkan.
            Console.ReadKey(); // Tahan pesan untuk dibaca.
            return; // Kembali tanpa mengubah pengaturan aktif.
        } // Selesai memeriksa keberadaan tim.

        Console.WriteLine("================================"); // Cetak pembatas bagian atas.
        Console.WriteLine("        BANDINGKAN REGULASI"); // Beri judul fitur simulasi.
        Console.WriteLine("================================"); // Tutup judul.
        Console.WriteLine($"Cabang olahraga : {cabangOlahraga}"); // Tampilkan cabang yang menentukan opsi regulasi.
        Console.WriteLine($"Regulasi aktif  : {namaRegulasi}"); // Catat regulasi saat ini sebagai acuan.
        Console.WriteLine("Perbandingan menggunakan hasil pertandingan yang sudah tersimpan."); // Tegaskan tidak ada pertandingan baru yang dibuat.
        Console.WriteLine(); // Beri jarak sebelum hasil simulasi.

        // Simpan pengaturan asli karena tiap simulasi sementara mengganti nilai regulasi di memori.
        int pilihanLama = jenisRegulasi; // Simpan nomor aturan aktif agar dapat dipulihkan.
        int poinMenangLama = poinMenang; // Simpan poin kemenangan yang sedang dipakai.
        int poinSeriLama = poinSeri; // Simpan poin seri yang sedang dipakai.
        int poinKalahLama = poinKalah; // Simpan poin kekalahan jika ada.
        string namaLama = namaRegulasi; // Simpan nama aturan aktif untuk ditampilkan lagi sesudah simulasi.
        bool seriLama = menggunakanSeri; // Simpan kebijakan boleh-seri atau tidak.

        int pilihanMaksimal = 2; // Sebagian besar cabang memiliki dua pilihan regulasi.
        if (cabangOlahraga == "Sepak Bola") pilihanMaksimal = 3; // Sepak bola memiliki tiga opsi, jadi jumlah putaran diperbanyak.

        for (int pilihan = 1; pilihan <= pilihanMaksimal; pilihan++) // Uji setiap nomor regulasi yang tersedia untuk cabang ini.
        { // Awal simulasi satu pilihan.
            AturRegulasiSementara(pilihan); // Pasang aturan pilihan ke variabel sementara turnamen.
            HitungStatistik(); // Hitung ulang poin dan hasil dengan aturan simulasi tersebut.

            Console.WriteLine($"Regulasi {pilihan}: {namaRegulasi}"); // Beri label agar hasil tiap simulasi tidak tertukar.

            for (int i = 0; i < jumlahTim; i++) // Cetak rekap ringkas seluruh tim untuk aturan yang sedang diuji.
            { // Awal menampilkan satu tim pada simulasi.
                Console.WriteLine($"{namaTim[i]} - Menang: {statistikTim[i, 1]}, Seri: {statistikTim[i, 2]}, Kalah: {statistikTim[i, 3]}, Poin: {statistikTim[i, 7]}"); // Tampilkan nama dan hasil penting tanpa mengurutkan klasemen.
            } // Semua tim sudah ditampilkan untuk regulasi ini.

            Console.WriteLine(); // Pisahkan hasil antar regulasi.
        } // Selesai mensimulasikan seluruh opsi.

        // Pulihkan pengaturan supaya simulasi tidak diam-diam mengubah regulasi turnamen sebenarnya.
        jenisRegulasi = pilihanLama; // Kembalikan nomor regulasi aktif sebelumnya.
        poinMenang = poinMenangLama; // Pulihkan poin menang.
        poinSeri = poinSeriLama; // Pulihkan poin seri.
        poinKalah = poinKalahLama; // Pulihkan poin kalah.
        namaRegulasi = namaLama; // Pulihkan nama regulasi yang tampil di menu/klasemen.
        menggunakanSeri = seriLama; // Pulihkan aturan hasil seri.
        HitungStatistik(); // Bangun kembali rekap agar sesuai pengaturan asli, bukan simulasi terakhir.

        Console.WriteLine("Regulasi aktif tidak diubah oleh fitur perbandingan."); // Konfirmasi efek simulasi hanya untuk tampilan.
        Console.WriteLine("Tekan tombol apa saja untuk kembali."); // Instruksikan cara kembali ke menu.
        Console.ReadKey(); // Tahan hasil perbandingan sampai tombol ditekan.
    } // Selesai membandingkan regulasi.


    // Mengatur variabel regulasi sementara saat fitur perbandingan dijalankan.
    static void AturRegulasiSementara(int pilihan) // Menyiapkan nilai regulasi sesuai cabang untuk satu putaran perbandingan.
    { // Mulai mengatur aturan simulasi sementara.
        if (cabangOlahraga == "Sepak Bola") // Cabang sepak bola memiliki tiga pilihan aturan.
        { // Awal pengaturan opsi sepak bola.
            if (pilihan == 1) // Opsi pertama adalah sistem modern.
            { // Awal nilai sepak bola modern.
                jenisRegulasi = 1; namaRegulasi = "Modern"; // Simpan identitas aturan pertama.
                poinMenang = 3; poinSeri = 1; poinKalah = 0; menggunakanSeri = true; // Atur nilai poin dan izinkan hasil seri.
            } // Selesai mengatur sepak bola modern.
            else if (pilihan == 2) // Opsi kedua memakai Head-to-Head sebagai tie-breaker.
            { // Awal nilai sepak bola Head-to-Head.
                jenisRegulasi = 2; namaRegulasi = "Head-to-Head First"; // Tandai nomor dan nama aturan kedua.
                poinMenang = 3; poinSeri = 1; poinKalah = 0; menggunakanSeri = true; // Sistem poinnya tetap tiga-satu-nol.
            } // Selesai mengatur sepak bola H2H.
            else // Opsi ketiga adalah sistem klasik.
            { // Awal nilai sepak bola klasik.
                jenisRegulasi = 3; namaRegulasi = "Klasik"; // Tandai identitas aturan ketiga.
                poinMenang = 2; poinSeri = 1; poinKalah = 0; menggunakanSeri = true; // Atur skema dua-satu-nol dan seri tetap boleh.
            } // Selesai mengatur sepak bola klasik.
        } // Selesai memilih aturan sepak bola.
        else if (cabangOlahraga == "Futsal") // Cabang futsal memiliki pilihan standar dan adu penalti.
        { // Awal pengaturan opsi futsal.
            if (pilihan == 1) // Opsi pertama membolehkan skor seri.
            { // Awal nilai futsal standar.
                jenisRegulasi = 4; namaRegulasi = "Standar"; // Simpan identitas aturan futsal standar.
                poinMenang = 3; poinSeri = 1; poinKalah = 0; menggunakanSeri = true; // Atur poin tiga-satu-nol dan izinkan seri.
            } // Selesai mengatur futsal standar.
            else // Pilihan kedua menentukan pemenang lewat adu penalti jika skor sama.
            { // Awal nilai futsal penalti.
                jenisRegulasi = 5; namaRegulasi = "Tanpa Seri dengan Adu Penalti"; // Simpan identitas aturan penalti.
                poinMenang = 3; poinSeri = 0; poinKalah = 0; menggunakanSeri = false; // Seri tidak berdiri sendiri; penalti memutus hasil.
            } // Selesai mengatur futsal penalti.
        } // Selesai memilih aturan futsal.
        else if (cabangOlahraga == "Bola Basket") // Basket menyediakan skema poin standar dan persentase menang.
        { // Awal pengaturan opsi basket.
            if (pilihan == 1) // Opsi pertama mencatat poin liga standar.
            { // Awal nilai basket standar.
                jenisRegulasi = 6; namaRegulasi = "Standar"; // Simpan identitas opsi pertama.
                poinMenang = 2; poinSeri = 0; poinKalah = 1; menggunakanSeri = false; // Menang bernilai dua dan kalah satu; seri dilarang.
            } // Selesai mengatur basket standar.
            else // Opsi kedua menentukan urutan lewat persentase kemenangan.
            { // Awal nilai basket persentase.
                jenisRegulasi = 7; namaRegulasi = "Persentase Kemenangan"; // Tandai regulasi persentase.
                poinMenang = 1; poinSeri = 0; poinKalah = 0; menggunakanSeri = false; // Satu menang hanya menjadi penghitung persentase internal.
            } // Selesai mengatur basket persentase.
        } // Selesai memilih aturan basket.
        else if (cabangOlahraga == "Bola Voli") // Untuk voli tersedia aturan poin berdasarkan set atau kemenangan.
        { // Awal pengaturan opsi voli.
            if (pilihan == 1) // Opsi pertama memberi poin menurut skor set.
            { // Awal nilai voli berdasarkan set.
                jenisRegulasi = 8; namaRegulasi = "Poin Berdasarkan Set"; // Tandai aturan set.
                poinMenang = 0; poinSeri = 0; poinKalah = 0; menggunakanSeri = false; // Poin dihitung khusus dari skor set di helper.
            } // Selesai mengatur voli berdasarkan set.
            else // Opsi kedua memberi nilai sederhana untuk kemenangan.
            { // Awal nilai voli kemenangan sederhana.
                jenisRegulasi = 9; namaRegulasi = "Kemenangan Sederhana"; // Tandai aturan kemenangan biasa.
                poinMenang = 2; poinSeri = 0; poinKalah = 0; menggunakanSeri = false; // Kemenangan memberi dua poin dan seri dilarang.
            } // Selesai mengatur voli sederhana.
        } // Selesai memilih aturan voli.
        else if (cabangOlahraga == "Bulu Tangkis Beregu") // Beregu bulu tangkis punya aturan menang-pertemuan dan poin partai.
        { // Awal pengaturan opsi bulu tangkis.
            if (pilihan == 1) // Opsi pertama hanya melihat siapa yang menang dalam satu pertemuan beregu.
            { // Awal nilai kemenangan pertemuan.
                jenisRegulasi = 10; namaRegulasi = "Kemenangan Pertemuan"; // Simpan identitas regulasi pertama.
                poinMenang = 2; poinSeri = 0; poinKalah = 0; menggunakanSeri = false; // Pemenang mendapat dua poin, hasil seri tidak berlaku.
            } // Selesai mengatur kemenangan pertemuan.
            else // Opsi kedua menjumlahkan hasil partai individu yang dimenangi.
            { // Awal nilai poin pertandingan individu.
                jenisRegulasi = 11; namaRegulasi = "Poin Pertandingan Individu"; // Simpan identitas regulasi kedua.
                poinMenang = 1; poinSeri = 0; poinKalah = 0; menggunakanSeri = false; // Poin utama dihitung khusus dari skor partai.
            } // Selesai mengatur poin partai individu.
        } // Selesai memilih aturan bulu tangkis beregu.
    } // Selesai mengatur satu regulasi sementara.


    // ==============================
    // FITUR TAMBAHAN - RESET TURNAMEN
    // ==============================
    // Jembatan tahap: ini jalur untuk mengosongkan turnamen dan file simpanannya.
    // Fungsinya: menghapus identitas tim, hasil pertandingan, dan data tersimpan setelah ada konfirmasi.
    // Harapan outputnya: turnamen kembali kosong, atau tidak berubah jika reset dibatalkan.

    // Menghapus seluruh data turnamen setelah admin memberikan konfirmasi.
    static void ResetTurnamen() // Menghapus file dan data turnamen setelah Admin memberi persetujuan.
    { // Mulai proses reset.
        Console.Clear(); // Bersihkan layar sebelum meminta konfirmasi.
        Console.WriteLine("================================"); // Cetak batas atas judul.
        Console.WriteLine("          RESET TURNAMEN"); // Tegaskan fitur yang sedang dibuka.
        Console.WriteLine("================================"); // Tutup judul.
        Console.WriteLine("Seluruh data tim dan pertandingan akan dihapus."); // Jelaskan dampak reset sebelum tindakan permanen.
        Console.Write("Yakin ingin melanjutkan? (Y/T): "); // Minta persetujuan eksplisit dari pengguna.
        string konfirmasi = Console.ReadLine(); // Simpan jawaban untuk menentukan apakah reset dilanjutkan.

        if (konfirmasi == "Y" || konfirmasi == "y") // Hanya huruf Y besar/kecil yang mengonfirmasi penghapusan.
        { // Awal reset yang disetujui.
            try // File bisa gagal dihapus karena izin atau sedang digunakan, jadi operasi dilindungi.
            { // Awal percobaan menghapus file tersimpan.
                if (File.Exists(namaFile)) // Periksa keberadaan file agar tidak mencoba menghapus file yang tak ada.
                { // Awal penghapusan file yang ditemukan.
                    File.Delete(namaFile); // Hapus file terlebih dahulu sebelum membersihkan data memori.
                } // File sudah tidak ada atau berhasil dihapus.
            } // Selesai mencoba menghapus file.
            catch (Exception ex) // Tangkap kegagalan operasi file dan simpan detail penyebab.
            { // Awal penanganan kegagalan reset.
                Console.WriteLine("Reset gagal karena file data tidak bisa dihapus: " + ex.Message); // Tampilkan alasan supaya kegagalan tidak disamarkan.
                Console.ReadKey(); // Tahan pesan agar bisa dibaca.
                return; // Jangan hapus data di memori jika file gagal dihapus.
            } // Selesai menangani kegagalan file.

            KosongkanDataTurnamen(); // File sudah aman dihapus, sekarang bersihkan data turnamen yang ada di RAM.
            Console.WriteLine("Turnamen berhasil direset."); // Konfirmasi seluruh proses reset berhasil.
        } // Selesai reset yang disetujui.
        else // Jawaban selain Y/y berarti tidak ada persetujuan.
        { // Awal pembatalan reset.
            Console.WriteLine("Reset dibatalkan."); // Beri tahu bahwa data tetap dipertahankan.
        } // Selesai menangani pembatalan.

        Console.ReadKey(); // Tunggu tombol agar pesan hasil reset terbaca.
    } // Selesai menjalankan atau membatalkan reset.


    // Mengosongkan data di memori tanpa mengubah file.
    static void KosongkanDataTurnamen() // Mengembalikan seluruh variabel dan array ke kondisi awal tanpa mengubah file.
    { // Mulai mengosongkan data yang berada di memori.
        cabangOlahraga = ""; // Kosongkan nama cabang karena belum ada turnamen aktif.
        namaRegulasi = ""; // Kosongkan label regulasi sebelumnya.
        jenisRegulasi = 0; // Nol menandakan belum ada jenis regulasi yang dipilih.
        poinMenang = 0; // Hapus nilai poin menang turnamen lama.
        poinSeri = 0; // Hapus nilai poin seri turnamen lama.
        poinKalah = 0; // Hapus nilai poin kalah turnamen lama.
        menggunakanSeri = false; // Kembalikan kebijakan seri ke kondisi awal/nonaktif.
        jumlahTim = 0; // Tandai bahwa tidak ada baris tim aktif.
        jumlahPertandingan = 0; // Tandai bahwa tidak ada baris pertandingan aktif.

        for (int i = 0; i < 20; i++) // Kosongkan seluruh slot kapasitas tim, bukan hanya slot yang dulu terpakai.
        { // Awal mengosongkan satu baris tim.
            namaTim[i] = ""; // Buang nama tim asli dari slot ke-i.
            namaTimUrut[i] = ""; // Buang salinan nama yang dipakai untuk klasemen.

            for (int j = 0; j < 9; j++) // Kosongkan sembilan kolom statistik pada dua array.
            { // Awal membersihkan satu kolom statistik.
                statistikTim[i, j] = 0; // Reset rekap asli.
                statistikTimUrut[i, j] = 0; // Reset salinan untuk urutan klasemen.
            } // Semua kolom statistik baris ini sudah nol.
        } // Semua slot tim dan statistik sudah dikosongkan.

        for (int i = 0; i < 200; i++) // Bersihkan seluruh kapasitas penyimpanan pertandingan.
        { // Awal mengosongkan satu baris pertandingan.
            for (int j = 0; j < 5; j++) // Setiap pertandingan mempunyai lima kolom data.
            { // Awal membersihkan satu kolom pertandingan.
                dataPertandingan[i, j] = 0; // Hilangkan nilai lama sebelum mengisi sentinel khusus penalti.
            } // Semua kolom baris pertandingan ini sudah nol.
            dataPertandingan[i, 4] = -1; // Pulihkan penanda bahwa tidak ada pemenang penalti pada slot kosong.
        } // Semua baris pertandingan sudah dibersihkan.
    } // Selesai mengembalikan data memori ke keadaan awal.


    // ==============================
    // TAHAP 7 - PENYIMPANAN FILE TXT
    // ==============================
    // Nah, tahap ini menjaga data supaya bisa dipakai lagi setelah program ditutup.
    // Fungsinya: menulis identitas turnamen, daftar tim, dan hasil pertandingan dengan format berurutan.
    // Harapan outputnya: file data_turnamen.txt berisi data terbaru yang bisa dibaca lagi oleh program.

    // Menyimpan identitas turnamen, daftar tim, dan seluruh pertandingan ke file TXT.
    static void SimpanData() // Menulis kondisi turnamen sekarang ke file TXT dengan urutan format yang disepakati.
    { // Mulai proses penyimpanan.
        try // Penulisan bisa gagal karena izin atau masalah file, jadi tangani kegagalannya.
        { // Awal percobaan menulis file.
            using (StreamWriter penulis = new StreamWriter(namaFile)) // Buka file untuk ditulis; using akan menutupnya otomatis.
            { // Awal menuliskan isi file.
                penulis.WriteLine("SKORBOARD_V1"); // Baris pertama menandai versi format agar file yang berbeda dapat dikenali.
                penulis.WriteLine(cabangOlahraga); // Simpan nama cabang olahraga aktif.
                penulis.WriteLine(namaRegulasi); // Simpan nama regulasi untuk dibaca manusia.
                penulis.WriteLine(jenisRegulasi); // Simpan nomor regulasi yang dipakai program saat memuat ulang.
                penulis.WriteLine(jumlahTim); // Simpan jumlah nama tim yang harus dibaca berikutnya.

                for (int i = 0; i < jumlahTim; i++) // Tulis hanya nama tim pada slot yang aktif.
                { // Awal menulis satu nama tim.
                    penulis.WriteLine(namaTim[i]); // Simpan satu nama pada satu baris agar mudah dibaca kembali.
                } // Semua nama tim aktif sudah ditulis.

                penulis.WriteLine(jumlahPertandingan); // Simpan jumlah baris pertandingan setelah daftar tim.

                for (int i = 0; i < jumlahPertandingan; i++) // Tulis setiap baris pertandingan yang tercatat.
                { // Awal menulis satu pertandingan.
                    penulis.WriteLine($"{dataPertandingan[i, 0]}|{dataPertandingan[i, 1]}|{dataPertandingan[i, 2]}|{dataPertandingan[i, 3]}|{dataPertandingan[i, 4]}"); // Gabungkan indeks tim, lawan, dua skor, dan penalti dengan pemisah |.
                } // Semua data pertandingan aktif sudah ditulis.
            } // Keluar dari using dan tutup file setelah seluruh baris selesai.

            Console.WriteLine("Data berhasil disimpan ke " + namaFile); // Konfirmasi hanya setelah penulisan tidak melempar error.
        } // Selesai mencoba penyimpanan.
        catch // Jika ada exception, jangan menganggap data berhasil tersimpan.
        { // Awal penanganan kegagalan simpan.
            // Contohnya file tidak bisa ditulis; pesan harus jelas agar kegagalan tidak terlihat seperti sukses.
            Console.WriteLine("Terjadi kesalahan saat menyimpan data."); // Beri tahu pengguna ada masalah pada penyimpanan.
        } // Selesai menangani kegagalan simpan.
    } // Selesai menyimpan data turnamen.


    // MUAT DATA TURNAMEN
    // Jembatan tahap: ini bagian baca dari penyimpanan; data di file dibangun ulang ke variabel program.
    // Fungsinya: memvalidasi format dan batas kapasitas sebelum data dipakai lagi.
    // Harapan outputnya: data turnamen siap digunakan, atau pesan gagal jika file tidak sesuai.
    static void MuatData() // Memungkinkan pengguna memuat ulang turnamen dari file secara manual.
    { // Mulai halaman pemuatan manual.
        Console.Clear(); // Bersihkan layar sebelum pesan pemuatan ditampilkan.

        if (!File.Exists(namaFile)) // Periksa file sebelum mencoba membacanya.
        { // Awal penanganan file yang belum ada.
            Console.WriteLine("File data_turnamen.txt belum ditemukan."); // Jelaskan bahwa belum ada data untuk diimpor.
            Console.ReadKey(); // Tahan pesan sampai terbaca.
            return; // Kembali karena tidak ada file yang bisa dimuat.
        } // Selesai memeriksa keberadaan file.

        try // Proses baca dan validasi bisa gagal; tangani error supaya pesan penyebab terlihat.
        { // Awal percobaan memuat file.
            MuatDataDariFile(); // Baca, validasi, dan terapkan data file ke variabel/array program.
            Console.WriteLine("Data turnamen berhasil dimuat."); // Konfirmasi jika seluruh tahapan berhasil.
        } // Selesai memuat tanpa error.
        catch (Exception ex) // Tangkap kegagalan baca atau validasi beserta detail error-nya.
        { // Awal penanganan file gagal dimuat.
            Console.WriteLine("Data gagal dimuat: " + ex.Message); // Tampilkan alasan spesifik supaya masalah tidak ditutupi.
        } // Selesai menangani kegagalan pemuatan manual.

        Console.ReadKey(); // Tahan pesan hasil sebelum kembali ke menu.
    } // Selesai proses pemuatan manual.


    // Membaca ke variabel sementara dulu supaya file yang tidak valid tidak merusak data turnamen aktif.
    static void MuatDataDariFile() // Membaca ke data sementara, memvalidasi semuanya, baru mengganti turnamen aktif.
    { // Mulai membangun ulang data dari file.
        string[] baris = File.ReadAllLines(namaFile); // Baca seluruh isi file TXT ke array, satu elemen untuk satu baris.
        int posisi = 0; // Penunjuk posisi baris yang akan dibaca selanjutnya.

        if (BacaBarisData(baris, ref posisi, "penanda format") != "SKORBOARD_V1") // Pastikan file memakai format yang dipahami versi program ini.
        { // Awal penolakan versi file yang tidak dikenali.
            throw new InvalidDataException("Format file tidak dikenali."); // Hentikan proses dengan pesan validasi yang jelas.
        } // File memiliki penanda versi yang benar.

        string olahragaSementara = BacaBarisData(baris, ref posisi, "cabang olahraga"); // Ambil nama cabang tanpa mengubah pilihan yang sedang aktif.
        string regulasiSementara = BacaBarisData(baris, ref posisi, "nama regulasi"); // Ambil label regulasi dari baris berikutnya.
        int jenisRegulasiSementara = BacaAngkaData( // Konversi nomor regulasi dan beri tahu helper nama data yang sedang dibaca.
            BacaBarisData(baris, ref posisi, "nomor regulasi"), "nomor regulasi"); // Ambil baris dan pastikan isinya angka.
        int jumlahTimSementara = BacaAngkaData( // Baca jumlah tim sebagai angka sebelum menentukan berapa nama yang harus diproses.
            BacaBarisData(baris, ref posisi, "jumlah tim"), "jumlah tim"); // Ambil baris jumlah tim dan validasi format angkanya.

        if (jumlahTimSementara != 0 && (jumlahTimSementara < 3 || jumlahTimSementara > 20)) // Terima kosong untuk file reset atau jumlah turnamen 3 sampai 20.
        { // Awal penolakan jumlah tim di luar kapasitas/aturan.
            throw new InvalidDataException("Jumlah tim di file harus 0 atau antara 3 sampai 20."); // Hentikan baca jika jumlah tim mustahil.
        } // Jumlah tim sementara kini berada di batas yang diizinkan.

        string[] namaTimSementara = new string[20]; // Siapkan ruang sementara maksimal 20 nama sebelum data aktif disentuh.
        for (int i = 0; i < jumlahTimSementara; i++) // Baca hanya sebanyak jumlah tim yang dideklarasikan di file.
        { // Awal membaca satu nama tim.
            string nama = BacaBarisData(baris, ref posisi, "nama tim").Trim(); // Ambil nama lalu buang spasi di awal/akhir.
            if (nama == "") // Nama kosong tidak boleh menjadi identitas tim.
            { // Awal menolak nama kosong.
                throw new InvalidDataException("Nama tim tidak boleh kosong."); // Hentikan pemuatan dengan penjelasan yang sesuai.
            } // Nama tim ini tidak kosong.

            for (int j = 0; j < i; j++) // Bandingkan dengan nama sebelumnya yang sudah dibaca.
            { // Awal pemeriksaan duplikat.
                if (string.Equals(nama, namaTimSementara[j], StringComparison.OrdinalIgnoreCase)) // Abaikan perbedaan huruf besar/kecil ketika membandingkan.
                { // Awal penolakan nama yang sama.
                    throw new InvalidDataException("Nama tim di file tidak boleh duplikat."); // Pastikan tiap tim punya identitas unik.
                } // Selesai menolak nama duplikat.
            } // Semua nama sebelumnya sudah diperiksa.

            namaTimSementara[i] = nama; // Simpan nama yang lolos ke array sementara.
        } // Semua nama tim sementara sudah dibaca dan divalidasi.

        int jumlahPertandinganSementara = BacaAngkaData( // Baca jumlah pertandingan untuk menentukan jumlah baris setelahnya.
            BacaBarisData(baris, ref posisi, "jumlah pertandingan"), "jumlah pertandingan"); // Ambil nilai dan pastikan berupa angka bulat.
        if (jumlahPertandinganSementara < 0 || jumlahPertandinganSementara > 200) // Batasi jumlah ke kapasitas array pertandingan.
        { // Awal penolakan jumlah pertandingan di luar batas.
            throw new InvalidDataException("Jumlah pertandingan di file harus antara 0 sampai 200."); // Hentikan proses sebelum indeks array terlampaui.
        } // Jumlah pertandingan sementara valid.
        if (jumlahTimSementara == 0 && jumlahPertandinganSementara > 0) // Pertandingan tidak mungkin merujuk ke tim jika tidak ada tim.
        { // Awal penolakan pertandingan tanpa daftar tim.
            throw new InvalidDataException("File berisi pertandingan, tetapi belum ada tim."); // Jelaskan inkonsistensi isi file.
        } // Data jumlah tim dan pertandingan konsisten.

        if (jumlahTimSementara == 0) // File kosong harus memiliki pengaturan turnamen kosong juga.
        { // Awal memeriksa konsistensi file kosong.
            if (olahragaSementara != "" || regulasiSementara != "" || jenisRegulasiSementara != 0) // Pastikan tidak ada metadata turnamen yang tertinggal.
            { // Awal penolakan metadata sisa.
                throw new InvalidDataException("Data turnamen kosong memiliki pengaturan yang tidak sesuai."); // Laporkan metadata yang tidak sesuai keadaan kosong.
            } // Metadata file kosong konsisten.
        } // Selesai memeriksa file turnamen kosong.
        else if (!RegulasiValidUntukCabang(olahragaSementara, jenisRegulasiSementara)) // Untuk turnamen berisi tim, nomor regulasi harus cocok dengan cabangnya.
        { // Awal penolakan pasangan cabang-regulasi.
            throw new InvalidDataException("Regulasi tidak sesuai dengan cabang olahraga."); // Cegah file menyetel aturan dari cabang lain.
        } // Metadata cabang dan regulasi sudah sesuai.

        int[,] pertandinganSementara = new int[200, 5]; // Siapkan tabel sementara maksimal 200 pertandingan dengan lima kolom.
        for (int i = 0; i < 200; i++) // Isi sentinel untuk seluruh kapasitas, termasuk slot yang belum terpakai.
        { // Awal menginisialisasi sentinel satu baris.
            pertandinganSementara[i, 4] = -1; // Nilai -1 menandai tidak ada pemenang penalti.
        } // Semua slot sementara punya penanda penalti yang konsisten.

        for (int i = 0; i < jumlahPertandinganSementara; i++) // Baca tepat sebanyak baris pertandingan yang dinyatakan di file.
        { // Awal membaca satu baris pertandingan dari file.
            string[] bagian = BacaBarisData(baris, ref posisi, "data pertandingan").Split('|'); // Pecah baris CSV sederhana berdasarkan pemisah pipa.
            if (bagian.Length != 5) // Setiap pertandingan harus memiliki lima nilai yang sesuai lima kolom.
            { // Awal menolak baris dengan format salah.
                throw new InvalidDataException("Setiap pertandingan harus memiliki tepat 5 data."); // Hentikan proses jika jumlah nilai tidak cocok.
            } // Baris pertandingan punya jumlah bagian yang benar.

            int tim1 = BacaAngkaData(bagian[0], "indeks tim pertama"); // Parse indeks array tim pertama.
            int tim2 = BacaAngkaData(bagian[1], "indeks tim kedua"); // Parse indeks array tim kedua.
            int skorTim1 = BacaAngkaData(bagian[2], "skor tim pertama"); // Parse skor pertama.
            int skorTim2 = BacaAngkaData(bagian[3], "skor tim kedua"); // Parse skor kedua.
            int pemenangPenalti = BacaAngkaData(bagian[4], "pemenang penalti"); // Parse indeks pemenang penalti atau -1.

            ValidasiDataPertandingan( // Cek rentang indeks, skor, dan aturan cabang/regulasi.
                olahragaSementara, jenisRegulasiSementara, jumlahTimSementara, // Kirim aturan yang dibaca dan jumlah tim sebagai batas indeks.
                tim1, tim2, skorTim1, skorTim2, pemenangPenalti); // Kirim semua nilai pertandingan yang baru diparse.

            pertandinganSementara[i, 0] = tim1; // Simpan indeks tim pertama pada kolom 0 sementara.
            pertandinganSementara[i, 1] = tim2; // Simpan indeks tim kedua pada kolom 1.
            pertandinganSementara[i, 2] = skorTim1; // Simpan skor pertama pada kolom 2.
            pertandinganSementara[i, 3] = skorTim2; // Simpan skor kedua pada kolom 3.
            pertandinganSementara[i, 4] = pemenangPenalti; // Simpan indeks pemenang penalti/sentinel pada kolom 4.
        } // Semua pertandingan yang disebut file sudah diparse dan divalidasi.

        if (posisi != baris.Length) // Setelah data diharapkan habis, tidak boleh ada baris tambahan tersembunyi.
        { // Awal penolakan data sisa.
            throw new InvalidDataException("File memiliki baris tambahan yang tidak dikenal."); // Laporkan format file yang berisi baris ekstra.
        } // Isi file sudah dibaca seluruhnya tanpa sisa.

        // Semua data sudah lolos validasi; baru sekarang ganti data turnamen aktif supaya file rusak tidak merusak memori.
        KosongkanDataTurnamen(); // Bersihkan turnamen lama hanya setelah seluruh file terbukti valid.
        cabangOlahraga = olahragaSementara; // Terapkan cabang yang sudah tervalidasi.
        namaRegulasi = regulasiSementara; // Terapkan nama regulasi dari file.
        jenisRegulasi = jenisRegulasiSementara; // Terapkan nomor regulasi untuk mengatur ulang aturan poin.
        jumlahTim = jumlahTimSementara; // Set jumlah baris tim aktif sesuai isi file.
        jumlahPertandingan = jumlahPertandinganSementara; // Set jumlah baris pertandingan aktif.

        for (int i = 0; i < jumlahTim; i++) // Pindahkan daftar nama valid dari penampung sementara ke array utama.
        { // Awal menyalin satu nama tim.
            namaTim[i] = namaTimSementara[i]; // Isi posisi asli tim ke-i.
        } // Semua nama aktif sudah diterapkan.
        for (int i = 0; i < jumlahPertandingan; i++) // Pindahkan data setiap pertandingan valid ke array program.
        { // Awal menyalin satu baris pertandingan.
            for (int j = 0; j < 5; j++) // Salin kelima kolom pertandingan.
            { // Awal menyalin satu nilai pertandingan.
                dataPertandingan[i, j] = pertandinganSementara[i, j]; // Terapkan nilai sementara ke tabel utama.
            } // Seluruh kolom pertandingan ke-i sudah tersalin.
        } // Semua pertandingan aktif sudah diterapkan.

        AturUlangPoinDariJenisRegulasi(); // Bangun nilai poin/kebijakan seri dari nomor regulasi yang tersimpan.
        HitungStatistik(); // Buat ulang statistik agar cocok dengan pertandingan dan aturan yang baru dimuat.
    } // Selesai membaca dan menerapkan file turnamen yang valid.


    static string BacaBarisData(string[] baris, ref int posisi, string namaData) // Mengambil baris berikutnya sambil melaporkan jika file terpotong.
    { // Mulai membaca satu baris berurutan.
        if (posisi >= baris.Length) // Indeks sudah melewati akhir berarti data yang diminta tidak tersedia.
        { // Awal penanganan file yang kekurangan baris.
            throw new InvalidDataException("File terpotong saat membaca " + namaData + "."); // Sertakan nama field agar pengguna tahu bagian yang hilang.
        } // Masih ada baris yang bisa dibaca.

        return baris[posisi++]; // Kembalikan baris saat ini, lalu naikkan posisi untuk pembacaan berikutnya.
    } // Selesai mengambil satu baris file.


    static int BacaAngkaData(string nilai, string namaData) // Mengubah teks dari file menjadi integer dengan error yang bisa dijelaskan.
    { // Mulai memvalidasi satu nilai angka.
        int hasil; // Tempat hasil parse jika teks berhasil dibaca sebagai bilangan bulat.
        if (!int.TryParse(nilai, out hasil)) // Parse aman tanpa exception jika teks bukan angka.
        { // Awal penolakan teks nonangka.
            throw new InvalidDataException("Nilai " + namaData + " bukan angka yang valid."); // Jelaskan field mana yang memiliki format angka salah.
        } // Nilai berhasil diubah menjadi integer.

        return hasil; // Kembalikan nilai yang sudah dipastikan berbentuk angka.
    } // Selesai mengonversi nilai angka dari file.


    static bool RegulasiValidUntukCabang(string olahraga, int jenis) // Menjaga agar nomor aturan di file cocok dengan cabang yang dipilih.
    { // Mulai memeriksa pasangan cabang dan nomor regulasi.
        if (olahraga == "Sepak Bola") return jenis >= 1 && jenis <= 3; // Nomor 1 sampai 3 disediakan khusus untuk sepak bola.
        if (olahraga == "Futsal") return jenis >= 4 && jenis <= 5; // Nomor 4 dan 5 adalah aturan futsal.
        if (olahraga == "Bola Basket") return jenis >= 6 && jenis <= 7; // Nomor 6 dan 7 adalah aturan basket.
        if (olahraga == "Bola Voli") return jenis >= 8 && jenis <= 9; // Nomor 8 dan 9 adalah aturan voli.
        if (olahraga == "Bulu Tangkis Beregu") return jenis >= 10 && jenis <= 11; // Nomor 10 dan 11 adalah aturan beregu bulu tangkis.
        return false; // Cabang tidak dikenal atau nomor di luar rentang dianggap tidak valid.
    } // Selesai memvalidasi pasangan cabang-regulasi.


    static void ValidasiDataPertandingan( // Memastikan nilai pertandingan dalam TXT sah sebelum masuk ke array aktif.
        string olahraga, int jenisRegulasi, int jumlahTim, // Konteks validasi menentukan cabang, regulasi, dan batas indeks tim.
        int tim1, int tim2, int skorTim1, int skorTim2, int pemenangPenalti) // Lima nilai pertandingan yang perlu diperiksa.
    { // Mulai memvalidasi satu catatan pertandingan.
        if (tim1 < 0 || tim1 >= jumlahTim || tim2 < 0 || tim2 >= jumlahTim || tim1 == tim2) // Indeks harus ada dalam rentang tim dan tidak boleh menunjuk tim yang sama.
        { // Awal penolakan pasangan tim yang salah.
            throw new InvalidDataException("Indeks tim pada pertandingan tidak valid."); // Hentikan pemuatan sebelum indeks dipakai untuk array.
        } // Kedua tim berbeda dan berada dalam rentang valid.
        if (skorTim1 < 0 || skorTim2 < 0) // Skor pertandingan tidak menerima angka negatif.
        { // Awal penolakan skor negatif.
            throw new InvalidDataException("Skor pertandingan tidak boleh negatif."); // Jelaskan bahwa nilai skor dari file tidak valid.
        } // Kedua skor merupakan nilai nonnegatif.

        bool skorSeri = skorTim1 == skorTim2; // Simpan kondisi seri agar tidak perlu membandingkan skor berulang kali.
        bool futsalPenalti = olahraga == "Futsal" && jenisRegulasi == 5 && skorSeri; // Seri hanya sah dengan pemenang penalti pada aturan futsal ini.
        if (pemenangPenalti != -1 && // Jika ada pemenang penalti yang dicatat, pastikan laga memang memakai adu penalti...
            (!futsalPenalti || (pemenangPenalti != tim1 && pemenangPenalti != tim2))) // ...dan indeks pemenang harus salah satu peserta laga.
        { // Awal penolakan pemenang penalti yang tidak sesuai.
            throw new InvalidDataException("Pemenang penalti harus salah satu tim yang bertanding."); // Jangan menerima indeks pemenang yang tidak ikut laga.
        } // Data penalti sesuai dengan konteks pertandingan.
        if (futsalPenalti && pemenangPenalti == -1) // Hasil seri pada regulasi futsal penalti wajib mencatat siapa pemenangnya.
        { // Awal penolakan hasil seri tanpa pemenang penalti.
            throw new InvalidDataException("Hasil seri Futsal regulasi adu penalti harus memiliki pemenang."); // Pastikan hasil laga bisa dihitung sebagai menang/kalah.
        } // Hasil seri futsal memiliki pemenang penalti yang tercatat.

        if ((olahraga == "Bola Voli" || olahraga == "Bulu Tangkis Beregu") && // Dua cabang ini menggunakan skor set/partai dengan batas tiga.
            (skorTim1 > 3 || skorTim2 > 3 || // Skor tidak boleh lebih dari tiga.
             (skorTim1 != 3 && skorTim2 != 3) || skorSeri)) // Salah satu pihak harus mencapai tiga dan skor tidak boleh sama.
        { // Awal penolakan format set/partai yang tidak sesuai.
            throw new InvalidDataException("Skor harus mengikuti format 3-0, 3-1, 3-2, atau kebalikannya."); // Beri petunjuk format skor yang bisa diterima.
        } // Skor voli/beregu memenuhi aturan set atau partai.
        if (olahraga == "Bola Basket" && skorSeri) // Basket tidak menerima hasil seri pada program ini.
        { // Awal penolakan hasil basket seri.
            throw new InvalidDataException("Pertandingan bola basket tidak boleh seri."); // Jelaskan aturan skor basket.
        } // Hasil basket bukan seri.
        if (skorSeri && !futsalPenalti && // Seri tanpa adu penalti tidak boleh lolos pada aturan yang tidak mengizinkannya...
            (olahraga == "Futsal" && jenisRegulasi == 5 || // ...futsal regulasi 5 wajib memutus seri dengan penalti...
             olahraga == "Bola Voli" || olahraga == "Bulu Tangkis Beregu" || // ...voli dan beregu juga tidak memakai hasil seri...
             olahraga == "Bola Basket")) // ...begitu juga bola basket.
        { // Awal penolakan seri yang tidak sesuai aturan.
            throw new InvalidDataException("Hasil seri tidak diperbolehkan untuk pertandingan ini."); // Laporkan bahwa hasil file bertentangan dengan regulasi.
        } // Semua aturan hasil seri telah lolos.
    } // Selesai memvalidasi satu pertandingan.


    // Memuat data otomatis saat program dibuka. File yang tidak ada memang bukan error.
    static void MuatDataDiam() // Memulihkan file otomatis saat program mulai jika file penyimpanan tersedia.
    { // Mulai pemuatan otomatis.
        if (!File.Exists(namaFile)) // Program baru tanpa file adalah kondisi normal, bukan error.
        { // Awal kondisi file belum ada.
            return; // Lanjutkan start program dengan data awal yang masih kosong.
        } // File tersedia sehingga pemuatan bisa dicoba.

        try // File bisa rusak atau tak terbaca, jadi prosesnya tetap dibungkus penanganan error.
        { // Awal mencoba memuat file startup.
            MuatDataDariFile(); // Pakai parser dan validasi yang sama dengan pemuatan manual.
        } // Selesai memuat otomatis tanpa masalah.
        catch (Exception ex) // Tangani kesalahan baca/validasi dan simpan detail penyebab.
        { // Awal penanganan file startup yang bermasalah.
            KosongkanDataTurnamen(); // Jangan biarkan data parsial atau lama dipakai setelah file gagal diproses.
            Console.WriteLine("Data turnamen otomatis gagal dimuat: " + ex.Message); // Beri tahu pengguna penyebab pemulihan gagal.
            Console.WriteLine("Tekan tombol apa saja untuk melanjutkan."); // Jelaskan bahwa program masih bisa dilanjutkan.
            Console.ReadKey(); // Tahan pesan sebelum tampilan menu berikutnya.
        } // Selesai menangani kegagalan pemuatan otomatis.
    } // Selesai mencoba pemulihan data saat startup.


    // Mengembalikan aturan poin berdasarkan nomor regulasi yang dibaca dari file.
    static void AturUlangPoinDariJenisRegulasi() // Menerjemahkan nomor aturan dari file menjadi pengaturan yang dipakai program.
    { // Mulai memulihkan konfigurasi regulasi.
        if (jenisRegulasi == 1) // Nomor satu berarti sepak bola modern.
        { // Awal memulihkan konfigurasi nomor 1.
            namaRegulasi = "Modern"; poinMenang = 3; poinSeri = 1; poinKalah = 0; menggunakanSeri = true; // Pulihkan nama dan aturan tiga-satu-nol dengan seri.
        } // Selesai mengatur regulasi 1.
        else if (jenisRegulasi == 2) // Nomor dua adalah sepak bola Head-to-Head First.
        { // Awal memulihkan konfigurasi nomor 2.
            namaRegulasi = "Head-to-Head First"; poinMenang = 3; poinSeri = 1; poinKalah = 0; menggunakanSeri = true; // Poin sama dengan modern, tie-breaker berbeda.
        } // Selesai mengatur regulasi 2.
        else if (jenisRegulasi == 3) // Nomor tiga adalah sistem sepak bola klasik.
        { // Awal memulihkan konfigurasi nomor 3.
            namaRegulasi = "Klasik"; poinMenang = 2; poinSeri = 1; poinKalah = 0; menggunakanSeri = true; // Pulihkan sistem dua-satu-nol.
        } // Selesai mengatur regulasi 3.
        else if (jenisRegulasi == 4) // Nomor empat adalah futsal standar.
        { // Awal memulihkan konfigurasi nomor 4.
            namaRegulasi = "Standar"; poinMenang = 3; poinSeri = 1; poinKalah = 0; menggunakanSeri = true; // Futsal standar mengizinkan seri.
        } // Selesai mengatur regulasi 4.
        else if (jenisRegulasi == 5) // Nomor lima adalah futsal tanpa seri dengan penalti.
        { // Awal memulihkan konfigurasi nomor 5.
            namaRegulasi = "Tanpa Seri dengan Adu Penalti"; poinMenang = 3; poinSeri = 0; poinKalah = 0; menggunakanSeri = false; // Pulihkan aturan seri harus diputus penalti.
        } // Selesai mengatur regulasi 5.
        else if (jenisRegulasi == 6) // Nomor enam adalah basket standar.
        { // Awal memulihkan konfigurasi nomor 6.
            namaRegulasi = "Standar"; poinMenang = 2; poinSeri = 0; poinKalah = 1; menggunakanSeri = false; // Pulihkan poin menang dua, kalah satu, dan seri dilarang.
        } // Selesai mengatur regulasi 6.
        else if (jenisRegulasi == 7) // Nomor tujuh mengurutkan basket dengan persentase menang.
        { // Awal memulihkan konfigurasi nomor 7.
            namaRegulasi = "Persentase Kemenangan"; poinMenang = 1; poinSeri = 0; poinKalah = 0; menggunakanSeri = false; // Satu kemenangan menjadi hitungan rasio, bukan poin liga biasa.
        } // Selesai mengatur regulasi 7.
        else if (jenisRegulasi == 8) // Nomor delapan memakai skor set voli sebagai nilai poin.
        { // Awal memulihkan konfigurasi nomor 8.
            namaRegulasi = "Poin Berdasarkan Set"; poinMenang = 0; poinSeri = 0; poinKalah = 0; menggunakanSeri = false; // Perhitungan khusus dilakukan helper menurut hasil set.
        } // Selesai mengatur regulasi 8.
        else if (jenisRegulasi == 9) // Nomor sembilan hanya memberi poin sederhana untuk menang voli.
        { // Awal memulihkan konfigurasi nomor 9.
            namaRegulasi = "Kemenangan Sederhana"; poinMenang = 2; poinSeri = 0; poinKalah = 0; menggunakanSeri = false; // Pulihkan dua poin per kemenangan tanpa seri.
        } // Selesai mengatur regulasi 9.
        else if (jenisRegulasi == 10) // Nomor sepuluh menghitung kemenangan pertemuan beregu.
        { // Awal memulihkan konfigurasi nomor 10.
            namaRegulasi = "Kemenangan Pertemuan"; poinMenang = 2; poinSeri = 0; poinKalah = 0; menggunakanSeri = false; // Pulihkan dua poin untuk kemenangan tim.
        } // Selesai mengatur regulasi 10.
        else if (jenisRegulasi == 11) // Nomor sebelas memakai jumlah partai individu yang dimenangi.
        { // Awal memulihkan konfigurasi nomor 11.
            namaRegulasi = "Poin Pertandingan Individu"; poinMenang = 1; poinSeri = 0; poinKalah = 0; menggunakanSeri = false; // Nilai partai aktual ditambahkan khusus lewat helper.
        } // Selesai mengatur regulasi 11.
    } // Selesai memulihkan semua variabel aturan berdasarkan nomor.
}

/*
NARASI PENJELASAN PROGRAM

Oke, jadi project ini adalah program scoreboard turnamen berbasis console yang dibuat menggunakan C#.
Program ini bisa dipakai untuk mengatur turnamen beberapa cabang olahraga, memasukkan hasil pertandingan,
menghitung statistik setiap tim, menampilkan klasemen, dan menyimpan data supaya bisa dibuka lagi nanti.
Cabang olahraga yang tersedia yaitu Sepak Bola, Futsal, Bola Basket, Bola Voli, dan Bulu Tangkis Beregu.
Program ini juga punya tiga role, yaitu Admin, Operator, dan Viewer, dengan pilihan menu yang berbeda-beda.

PENJELASAN TAHAP 1 SAMPAI 7

Tahap 1 - Kerangka Program
Di tahap ini program mulai berjalan dari method Main. Sebelum menu ditampilkan, program mencoba memuat
data turnamen yang pernah disimpan. Setelah itu, pengguna memilih role Admin, Operator, atau Viewer.
Menu ditampilkan lagi menggunakan do-while, jadi pengguna bisa melakukan beberapa hal tanpa program
langsung berhenti. Kalau pengguna memilih 0, data disimpan dan program selesai.
Harapannya, pengguna masuk ke menu sesuai role yang dipilih, atau keluar dengan aman lewat pilihan 0.

Tahap 2 - Variabel dan Array
Di tahap ini kita menyiapkan tempat untuk menyimpan informasi yang dipakai oleh bagian-bagian program.
Variabel biasa menyimpan satu nilai, misalnya nama cabang olahraga, nama regulasi, jumlah tim, atau jumlah
pertandingan. Array dipakai untuk menyimpan sekumpulan data, contohnya daftar tim, statistik, dan hasil
pertandingan. Karena variabel dan array ini dibuat di dalam class sebagai static, method lain di class
ProgramSkorboard bisa memakai dan memperbarui data yang sama.
Harapannya, semua data yang dibutuhkan sudah punya tempat sebelum turnamen mulai dijalankan.

Tahap 3 - Membuat Turnamen
Di tahap ini Admin memilih cabang olahraga, memilih regulasi yang cocok, lalu memasukkan jumlah dan nama
tim. Nama tim yang kosong atau sudah pernah dipakai akan diminta untuk diperbaiki. Kalau turnamen baru
dibuat, jumlah pertandingan dimulai lagi dari nol supaya catatan turnamen sebelumnya tidak ikut terbawa.
Harapannya, program punya identitas turnamen dan daftar tim yang siap dipakai untuk input pertandingan.

Tahap 4 - Input Pertandingan
Di tahap ini Operator atau Admin memilih dua tim, lalu memasukkan skor masing-masing. Program memeriksa
supaya nomor tim valid, tim tidak melawan dirinya sendiri, dan skor sesuai aturan cabang olahraga serta
regulasinya. Contohnya, olahraga yang tidak memperbolehkan seri akan menolak skor seri; Futsal dengan
regulasi adu penalti akan meminta pengguna memilih pemenang penalti.
Kalau hasilnya valid, data pertandingan masuk ke array dataPertandingan dan disimpan ke file TXT.
Harapannya, hasil pertandingan tercatat satu kali dan bisa dipakai untuk menghitung statistik.

Tahap 5 - Menghitung Statistik
Di tahap ini program membaca semua pertandingan yang sudah dicatat, lalu menghitung ulang statistik
setiap tim. Yang dihitung antara lain jumlah pertandingan, menang, seri, kalah, skor memasukkan, skor
kemasukan, selisih skor, dan poin sesuai regulasi yang aktif. Statistik dikosongkan dulu sebelum dihitung
ulang, supaya method ini aman dipanggil beberapa kali dan nilainya tidak bertambah dobel.
Harapannya, setiap kali ada hasil baru atau regulasi berubah, rekap tim tetap sesuai seluruh data pertandingan.

Tahap 6 - Menampilkan Klasemen
Di tahap ini program mengambil statistik terbaru, mengurutkan tim sesuai aturan peringkat, lalu menampilkan
tabel klasemen. Umumnya poin menjadi pembanding utama, lalu ada kriteria lanjutan seperti head-to-head,
selisih skor, atau skor memasukkan, tergantung regulasi. Untuk Bola Basket dengan regulasi persentase,
program menampilkan persentase kemenangan sebagai gantinya.
Harapannya, pengguna bisa melihat posisi dan rekap setiap tim berdasarkan regulasi turnamen saat ini.

Tahap 7 - Penyimpanan dan Pembacaan File TXT
Di tahap ini program menulis data ke file data_turnamen.txt supaya data tidak hilang saat program ditutup.
Program juga bisa membaca file itu lagi untuk mengisi kembali data turnamen. Jadi, istilah "import TXT"
di project ini maksudnya adalah memuat atau membaca data yang sudah disimpan dari file TXT ke dalam
variabel dan array program; bukan meng-import file kode atau menambahkan library baru.
Harapannya, turnamen bisa dilanjutkan dari data yang sebelumnya sudah disimpan.

ARRAY YANG DIPAKAI

Oke, sebelum bahas nama array satu-satu, array itu apa dulu? Array adalah tempat untuk menyimpan banyak
data yang jenisnya sama dengan satu nama variabel. Jadi, daripada bikin variabel namaTim1, namaTim2,
namaTim3, dan seterusnya, kita cukup punya satu array namaTim yang isinya bisa diakses satu per satu.

Cara membaca array satu dimensi itu pakai satu nomor indeks di dalam kurung siku: namaArray[indeks].
Contohnya namaTim[0] berarti mengambil nama tim pertama. Indeks array dimulai dari 0, jadi namaTim[1]
adalah tim kedua. Ini beda dengan nomor yang tampil di menu untuk pengguna, karena nomor menu dimulai
dari 1. Makanya pilihan nomor tim dikurangi 1 dulu sebelum dipakai untuk mengambil isi array.

Array namaTim menyimpan nama tim sesuai urutan saat tim dimasukkan, dengan kapasitas maksimal 20 tim.
Array ini jadi acuan utama saat program perlu mencari nama atau indeks asli sebuah tim.
Array namaTimUrut menyimpan salinan nama tim yang disusun ulang sesuai peringkat klasemen.
Nama di namaTimUrut harus tetap berpasangan dengan statistik pada baris yang sama di statistikTimUrut.
Dua array ini dipisah supaya klasemen bisa diurutkan tanpa mengacak urutan asli di namaTim.

Berikutnya ada array dua dimensi, yaitu array yang cara bacanya memakai dua indeks:
namaArray[baris, kolom]. Gampangnya, bayangkan tabel: indeks pertama memilih baris, indeks kedua
memilih kolom. Contohnya statistikTim[0, 1] berarti mengambil nilai pada baris tim pertama,
kolom Menang. Baris pertama ditulis indeks 0, begitu juga kolom pertama ditulis indeks 0.

Array statistikTim punya kapasitas 20 baris dan 9 kolom. Satu baris dipakai untuk satu tim, sedangkan
kolomnya punya urutan tetap: 0 jumlah pertandingan, 1 menang, 2 seri, 3 kalah, 4 skor memasukkan,
5 skor kemasukan, 6 selisih skor, 7 poin, dan 8 peringkat. Jadi, misalnya statistikTim[2, 7]
artinya mengambil poin milik tim pada baris ketiga. Kolom-kolom ini dijelaskan juga di bagian deklarasi
array supaya gampang dicocokkan saat membaca kode.
Array statistikTimUrut juga punya 20 baris dan 9 kolom, tetapi isinya salinan statistik yang dipakai
untuk klasemen. Saat nama tim ditukar posisinya karena pengurutan, seluruh nilai statistik pada baris
yang sama ikut ditukar supaya nama dan statistiknya tidak tertukar.

Array dataPertandingan punya kapasitas 200 baris dan 5 kolom. Satu baris mewakili satu pertandingan,
dan kolomnya dibaca seperti ini: 0 indeks tim pertama, 1 indeks tim kedua, 2 skor tim pertama,
3 skor tim kedua, dan 4 indeks tim yang menang adu penalti. Contohnya dataPertandingan[0, 2]
berarti skor tim pertama pada pertandingan pertama. Kalau nilai pada kolom pemenang penalti adalah -1,
artinya pertandingan itu tidak punya pemenang adu penalti.
Nanti HitungStatistik membaca baris-baris pertandingan ini satu per satu untuk menyusun rekap tiap tim.

TRY-CATCH

try-catch dipakai saat program berurusan dengan file TXT, karena proses baca atau tulis file bisa gagal.
Contohnya, file tidak bisa diakses, isi file tidak sesuai format, atau angka di dalam file tidak bisa dibaca.
Bagian di dalam try dijalankan lebih dulu. Kalau terjadi error, alur berpindah ke catch supaya program bisa
menangani kegagalan dan memberi informasi, bukan meneruskan proses membaca data yang belum tentu valid.

Saat menyimpan, SimpanData menampilkan pesan kalau penyimpanan gagal. Saat Admin memuat file secara manual,
MuatData memberi tahu bahwa data gagal dimuat. Sementara itu, MuatDataDiam dipanggil otomatis saat program
mulai; kalau pemuatan otomatis gagal, semua data turnamen di memori dikosongkan supaya data yang rusak
tidak dipakai. Pesan error juga ditampilkan dan pengguna diminta menekan tombol sebelum masuk ke menu.

CARA DATA TXT DISIMPAN DAN DIMUAT

Saat menyimpan, SimpanData menggunakan StreamWriter untuk menulis data secara berurutan ke
data_turnamen.txt. Baris pertama berisi penanda format SKORBOARD_V1. Setelah itu ada cabang olahraga,
nama dan nomor regulasi, jumlah tim, daftar nama tim, jumlah pertandingan, lalu data setiap pertandingan.
Lima nilai untuk satu pertandingan dipisahkan dengan tanda |, misalnya indeks tim, indeks lawan, dua skor,
dan indeks pemenang penalti.

Saat memuat, File.ReadAllLines membaca file menjadi kumpulan baris. Variabel posisi dipakai sebagai penunjuk
baris yang sedang dibaca: setelah satu data diambil, posisinya maju ke baris berikutnya. Program memeriksa
penanda format dan batas jumlah tim serta pertandingan, lalu memasukkan kembali data ke variabel dan array.
Untuk setiap pertandingan, Split('|') memisahkan lima nilai tadi agar bisa disimpan ke kolom yang benar.
Terakhir, aturan poin diatur ulang berdasarkan nomor regulasi dan statistik dihitung kembali dari hasil
pertandingan yang berhasil dimuat, baik saat Admin memuat manual maupun saat program membuka data otomatis.

Selain tujuh tahap utama tadi, ada juga fitur tambahan untuk melihat riwayat pertandingan, mengubah atau
membandingkan regulasi, serta mereset turnamen. Fitur-fitur ini melengkapi alur utama supaya Admin, Operator,
dan Viewer bisa menggunakan program sesuai kebutuhan dan batas aksesnya masing-masing.
*/

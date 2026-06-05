Siswa Kenso = new Siswa("Kenso", "kenso@gmail.com", "12345", "Siswa", "X PG 2");
Guru Pakde = new Guru("Pakde", "pakde@gmail.com", "67890", "Guru", "Sejarah");

Kenso.TampilkanInfo();
Kenso.SubmitTugas();

Console.WriteLine();

Pakde.TampilkanInfo();
Pakde.BeriNilai();

class User
{
    public string Nama;
    public string Email;
    public string Password;
    public string Role;

    public User(string nama, string email, string password, string role)
    {
        Nama = nama;
        Email = email;
        Password = password;
        Role = role;
    }
    public void TampilkanInfo()
    {
        Console.WriteLine("- Menampilkan Info User -");
        Console.WriteLine($"Nama: {Nama}");
        Console.WriteLine($"Role: {Role}");
    }
}

class Siswa : User
{
    public string Classname;
    public Siswa(string nama, string email, string password, string role, string classname) : base(nama, email, password, role)
    {
        Classname = classname;
    }
    public void SubmitTugas()
    {
        Console.WriteLine($"{Nama} Sudah Mengumpulkan Tugas.");
    }
}

class Guru : User
{
    public string Mapel;
    public Guru(string nama, string email, string password, string role, string mapel) : base(nama, email, password, role)
    {
        Mapel = mapel;
    }
    public void BeriNilai()
    {
        Console.WriteLine($"{Nama} Sudah Memberi Nilai.");
    }
}
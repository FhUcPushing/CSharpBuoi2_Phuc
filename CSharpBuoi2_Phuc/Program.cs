using System;
using System.Text;
namespace CSharpBuoi2_Phuc
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            // === Phần thông tin cá nhân ===
            string hoVaTen = "Đoàn Văn Phúc";
            int tuoi = 20;
            string mucTieu = "Trở thành Game Dev thành công trong tương lai!";
            string truongHoc = "Đại học Công nghệ Thông tin";   // em tự sửa tên trường nếu sai

            Console.WriteLine("Xin chào thầy!");
            Console.WriteLine("Em là Phúc, năm 2 CNTT.");
            Console.WriteLine("Hôm nay em bắt đầu học C# từ con số 0.\n");

            Console.WriteLine("--- Thông tin cá nhân ---");
            Console.WriteLine($"Họ và tên: {hoVaTen}");
            Console.WriteLine($"Tuổi: {tuoi}");
            Console.WriteLine($"Mục tiêu: {mucTieu}");
            Console.WriteLine($"Trường: {truongHoc}\n");

            // === Phần quản lý nhân vật game đơn giản ===
            Console.Write("Nhập tên nhân vật của bạn: ");
            string tenNV = Console.ReadLine();

            Console.Write("Nhập HP ban đầu: ");
            int hp = int.Parse(Console.ReadLine());

            Console.Write("Nhập tốc độ: ");
            float speed = float.Parse(Console.ReadLine());

            // In thông tin nhân vật đẹp
            Console.WriteLine("\n=== NHÂN VẬT ĐÃ ĐƯỢC TẠO ===");
            Console.WriteLine($"Tên nhân vật: {tenNV}");
            Console.WriteLine($"HP: {hp}");
            Console.WriteLine($"Speed: {speed}");

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}
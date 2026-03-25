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
            // Khai báo biến
            string hoVaTen = "Đoàn Văn Phúc";
            int tuoi = 20;
            string mucTieu = "Trở thành Game Dev thành công trong tương lai!";
            string truongHoc = "Đại học Mở Hà Nội";
            float diemTrungbinh = 8f;

            // In thông tin
            Console.WriteLine("Xin chào thầy!");
            Console.WriteLine("Em là Phúc, năm 2 CNTT.");
            Console.WriteLine("Hôm nay em bắt đầu học C# từ con số 0.");

            Console.WriteLine("\n--- Thông tin cá nhân ---");
            Console.WriteLine("Họ và tên: " + hoVaTen);
            Console.WriteLine("Tuổi: " + tuoi);
            Console.WriteLine("Mục tiêu: " + mucTieu);

            // Phần nhập từ bàn phím
            Console.Write("\nNhập tên nhân vật game của em: ");
            string tenNhanVat = Console.ReadLine();

            Console.Write("Nhập tuổi nhân vật: ");
            int tuoiNhanVat = int.Parse(Console.ReadLine());   // Chuyển chuỗi sang số

            Console.WriteLine("\nNhân vật của em:");
            Console.WriteLine("Tên: " + tenNhanVat);
            Console.WriteLine("Tuổi: " + tuoiNhanVat);

            // Phần nhập thông tin nhân vật của người dùng
            Console.WriteLine("------------------------");
            Console.Write("Nhập tên nhân vật của bạn: ");
            String tenNV = Console.ReadLine();
            Console.Write("Nhập máu ban đầu cho nhân vật của bạn: ");
            int hp = int.Parse(Console.ReadLine());
            float atk = 10f;
            Console.Write("Nhập tốc độ cho nhân vật của bạn: ");
            float speed = float.Parse(Console.ReadLine());
            Console.WriteLine("THÔNG TIN NHÂN VẬT CỦA NGƯỜI CHƠI");
            Console.WriteLine("Nhân vật " + tenNV + " đã được tạo với HP = " + hp + ", Speed = " + speed+", Atk = "+atk);
            Console.ReadKey();
        }
    }
}
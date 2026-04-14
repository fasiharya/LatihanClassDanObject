using LatihanClassDanObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LatihanClassDanObject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Mahasiswa saya = new Mahasiswa();
            Mahasiswa kamu = new Mahasiswa();

            saya.Nim = "25.11.6500";
            saya.Nama = "fasih";
            saya.Ipk = 3.8f;

            kamu.Nim = "25.11.6599";
            kamu.Nama = "raul";
            kamu.Ipk = 3.6f;

            saya.Registrasi();
            saya.IsiKrs();

            kamu.Registrasi();
            kamu.IsiKrs();

            Console.ReadKey();
        }
    }
}

using mvc.Models;
using System.Linq;

namespace mvc
{
    public static class Veritabani
    {
        public static List<Foto> Fotograflar = new List<Foto>();
        private static int _id = 1;

        public static void Ekle(Foto foto)
        {
            foto.Id = _id++;
            Fotograflar.Add(foto);
        }

        public static void Sil(int id)
        {
            var foto = Fotograflar.FirstOrDefault(x => x.Id == id);
            if (foto != null)
                Fotograflar.Remove(foto);
        }

        public static void Guncelle(Foto guncelFoto)
        {
            var foto = Fotograflar.FirstOrDefault(x => x.Id == guncelFoto.Id);

            if (foto != null)
            {
                foto.Description = guncelFoto.Description;

                if (!string.IsNullOrEmpty(guncelFoto.Url))
                    foto.Url = guncelFoto.Url;
            }
        }
    }
}
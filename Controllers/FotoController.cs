using Microsoft.AspNetCore.Mvc;
using mvc.Models;

namespace mvc.Controllers
{
    public class FotoController : Controller
    {
        private readonly IWebHostEnvironment _env;

        public FotoController(IWebHostEnvironment env)
        {
            _env = env;
        }

        public IActionResult Index()
        {
            return View(Veritabani.Fotograflar);
        }

        [HttpPost]
        public async Task<IActionResult> Ekle(IFormFile file, string description)
        {
            if (file != null)
            {
                string path = Path.Combine(_env.WebRootPath, "images");

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                string fullPath = Path.Combine(path, fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                Veritabani.Ekle(new Foto
                {
                    Url = "/images/" + fileName,
                    Description = description
                });
            }

            return RedirectToAction("Index");
        }
        public IActionResult Edit(int id)
        {
        var foto = Veritabani.Fotograflar.FirstOrDefault(x => x.Id == id);

            if (foto == null)
                    return NotFound();

            return View(foto);
        }
        [HttpPost]
public async Task<IActionResult> Edit(int id, string description, IFormFile file)
{
    var foto = Veritabani.Fotograflar.FirstOrDefault(x => x.Id == id);

    if (foto == null)
        return NotFound();

    string newUrl = null;

    if (file != null)
    {
        string path = Path.Combine(_env.WebRootPath, "images");

        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);

        string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
        string fullPath = Path.Combine(path, fileName);

        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        newUrl = "/images/" + fileName;
    }

    Veritabani.Guncelle(new Foto
    {
        Id = id,
        Description = description,
        Url = newUrl
    });

    return RedirectToAction("Index");
}

        public IActionResult Sil(int id)
        {
            Veritabani.Sil(id);
            return RedirectToAction("Index");
        }
    }
}
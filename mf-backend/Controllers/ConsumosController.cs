using mf_backend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace mf_backend.Controllers
{
    [Authorize]
    public class ConsumosController : Controller
    {
        private readonly AppDbContext _context;

        public ConsumosController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var dados = await _context.Consumos
                .Include(c => c.Veiculo)
                .ToListAsync();

            return View(dados);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["VeiculoId"] = new SelectList(await _context.Veiculos.ToListAsync(), "Id", "Nome");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Consumo consumo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(consumo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["VeiculoId"] = new SelectList(await _context.Veiculos.ToListAsync(), "Id", "Nome", consumo.VeiculoId);
            return View(consumo);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var consumo = await _context.Consumos.FindAsync(id);
            if (consumo == null)
                return NotFound();

            ViewData["VeiculoId"] = new SelectList(await _context.Veiculos.ToListAsync(), "Id", "Nome", consumo.VeiculoId);
            return View(consumo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Consumo consumo)
        {
            if (id != consumo.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(consumo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["VeiculoId"] = new SelectList(await _context.Veiculos.ToListAsync(), "Id", "Nome", consumo.VeiculoId);
            return View(consumo);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var consumo = await _context.Consumos
                .Include(c => c.Veiculo)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (consumo == null)
                return NotFound();

            return View(consumo);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var consumo = await _context.Consumos
                .Include(c => c.Veiculo)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (consumo == null)
                return NotFound();

            return View(consumo);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var consumo = await _context.Consumos.FindAsync(id);
            if (consumo == null)
                return NotFound();

            _context.Consumos.Remove(consumo);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}

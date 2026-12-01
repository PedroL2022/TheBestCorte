using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TheBestCorte.Web.Data;
using TheBestCorte.Web.Models;

namespace TheBestCorte.Web.Controllers;

[Authorize]
public class CitasController : Controller
{
    private readonly AppDbContext _db;

    public CitasController(AppDbContext db) => _db = db;

    // READ
    public async Task<IActionResult> Index() =>
        View(await _db.Citas.OrderBy(c => c.FechaHora).ToListAsync());

    // CREATE
    public IActionResult Create()
    {
        CargarServicios();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Cliente,Telefono,Servicio,FechaHora,Notas")] Cita cita)
    {
        await ValidarReglas(cita);
        if (!ModelState.IsValid)
        {
            CargarServicios(cita.Servicio);
            return View(cita);
        }

        _db.Citas.Add(cita);
        await _db.SaveChangesAsync();
        TempData["Mensaje"] = "Cita creada";
        return RedirectToAction(nameof(Index));
    }

    // UPDATE
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var cita = await _db.Citas.FindAsync(id);
        if (cita == null) return NotFound();

        CargarServicios(cita.Servicio);
        return View(cita);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Cliente,Telefono,Servicio,FechaHora,Notas")] Cita cita)
    {
        if (id != cita.Id) return NotFound();

        await ValidarReglas(cita);
        if (!ModelState.IsValid)
        {
            CargarServicios(cita.Servicio);
            return View(cita);
        }

        try
        {
            _db.Update(cita);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _db.Citas.AnyAsync(c => c.Id == id)) return NotFound();
            throw;
        }

        TempData["Mensaje"] = "Cita actualizada";
        return RedirectToAction(nameof(Index));
    }

    // DELETE
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var cita = await _db.Citas.FirstOrDefaultAsync(c => c.Id == id);
        if (cita == null) return NotFound();

        return View(cita);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cita = await _db.Citas.FindAsync(id);
        if (cita != null)
        {
            _db.Citas.Remove(cita);
            await _db.SaveChangesAsync();
            TempData["Mensaje"] = "Cita eliminada";
        }
        return RedirectToAction(nameof(Index));
    }

    // Reglas extra: servicio válido y horario libre
    private async Task ValidarReglas(Cita cita)
    {
        if (!string.IsNullOrEmpty(cita.Servicio) && !Servicios.Lista.Contains(cita.Servicio))
            ModelState.AddModelError(nameof(Cita.Servicio), "Servicio no válido");

        if (cita.FechaHora != null &&
            await _db.Citas.AnyAsync(c => c.FechaHora == cita.FechaHora && c.Id != cita.Id))
            ModelState.AddModelError(nameof(Cita.FechaHora), "Ya existe una cita a esa hora");
    }

    private void CargarServicios(string seleccionado = null) =>
        ViewBag.Servicios = new SelectList(Servicios.Lista, seleccionado);
}

using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Plataforma_EAD.Data;
using Plataforma_EAD.Models;

namespace Plataforma_EAD.Controllers
{
    [Authorize]
    public class AlunosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AlunosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Alunos
        public async Task<IActionResult> Index(string searchString)
        {
            ViewData["CurrentFilter"] = searchString;
            
            var alunos = _context.Alunos
                .Include(a => a.Matriculas)
                .ThenInclude(m => m.Curso)
                .AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                alunos = alunos.Where(a => a.Nome.Contains(searchString) ||
                                      (a.Email != null && a.Email.Contains(searchString)));
            }

            return View(await alunos.ToListAsync());
        }

        // GET: Alunos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aluno = await _context.Alunos
                .Include(a => a.Matriculas)
                .ThenInclude(m => m.Curso)
                .FirstOrDefaultAsync(m => m.Id == id);
                
            if (aluno == null)
            {
                return NotFound();
            }

            return View(aluno);
        }

        // GET: Alunos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Alunos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nome,Email,Telefone")] Aluno aluno)
        {
            // Verificar se o email j� existe
            var emailExistente = await _context.Alunos.AnyAsync(a => a.Email == aluno.Email);
            if (emailExistente)
            {
                ModelState.AddModelError("Email", "Este e-mail j� est� cadastrado.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(aluno);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Aluno cadastrado com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            return View(aluno);
        }

        // GET: Alunos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aluno = await _context.Alunos.FindAsync(id);
            if (aluno == null)
            {
                return NotFound();
            }
            return View(aluno);
        }

        // POST: Alunos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Email,Telefone")] Aluno aluno)
        {
            if (id != aluno.Id)
            {
                return NotFound();
            }

            // Verificar se o email j� existe em outro aluno
            var emailExistente = await _context.Alunos.AnyAsync(a => a.Email == aluno.Email && a.Id != aluno.Id);
            if (emailExistente)
            {
                ModelState.AddModelError("Email", "Este e-mail j� est� cadastrado por outro aluno.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(aluno);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Aluno atualizado com sucesso!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AlunoExists(aluno.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(aluno);
        }

        // GET: Alunos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aluno = await _context.Alunos
                .Include(a => a.Matriculas)
                .ThenInclude(m => m.Curso)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (aluno == null)
            {
                return NotFound();
            }

            return View(aluno);
        }

        // POST: Alunos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var aluno = await _context.Alunos.FindAsync(id);
            
            // Verificar se o aluno possui matr�culas
            var temMatriculas = await _context.Matriculas.AnyAsync(m => m.AlunoId == id);
            
            if (temMatriculas)
            {
                TempData["ErrorMessage"] = "N�o � poss�vel excluir um aluno com matr�culas ativas.";
                return RedirectToAction(nameof(Index));
            }
            
            if (aluno != null)
            {
                _context.Alunos.Remove(aluno);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Aluno exclu�do com sucesso!";
            }
            
            return RedirectToAction(nameof(Index));
        }

        private bool AlunoExists(int id)
        {
            return _context.Alunos.Any(e => e.Id == id);
        }
    }
}
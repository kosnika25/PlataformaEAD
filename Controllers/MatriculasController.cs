using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Plataforma_EAD.Data;
using Plataforma_EAD.Models;

namespace Plataforma_EAD.Controllers
{
    [Authorize]
    public class MatriculasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MatriculasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Matriculas
        public async Task<IActionResult> Index()
        {
            var matriculas = await _context.Matriculas
                .Include(m => m.Aluno)
                .Include(m => m.Curso)
                .ToListAsync();
            return View(matriculas);
        }

        // GET: Matriculas/Details/5
        public async Task<IActionResult> Details(int? alunoId, int? cursoId)
        {
            if (alunoId == null || cursoId == null)
            {
                return NotFound();
            }

            var matricula = await _context.Matriculas
                .Include(m => m.Aluno)
                .Include(m => m.Curso)
                .FirstOrDefaultAsync(m => m.AlunoId == alunoId && m.CursoId == cursoId);
                
            if (matricula == null)
            {
                return NotFound();
            }

            return View(matricula);
        }

        // GET: Matriculas/Create
        public IActionResult Create()
        {
            ViewData["AlunoId"] = new SelectList(_context.Alunos, "Id", "Nome");
            ViewData["CursoId"] = new SelectList(_context.Cursos, "Id", "Titulo");
            return View();
        }

        // POST: Matriculas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AlunoId,CursoId,PrecoPago,Status,Progresso,NotaFinal")] Matricula matricula)
        {
            // Verificar se j� existe esta matr�cula
            var existeMatricula = await _context.Matriculas
                .AnyAsync(m => m.AlunoId == matricula.AlunoId && m.CursoId == matricula.CursoId);

            if (existeMatricula)
            {
                ModelState.AddModelError("", "Este aluno j� est� matriculado neste curso.");
            }

            // Valida��o para o status Conclu�do exigir Progresso = 100
            if (matricula.Status == StatusMatricula.Concluido && matricula.Progresso < 100)
            {
                ModelState.AddModelError("Status", "O status Conclu�do s� pode ser selecionado se o progresso for 100%.");
            }

            if (ModelState.IsValid)
            {
                // Definir a data como a data atual (UTC)
                matricula.Data = DateTime.UtcNow;
                
                _context.Add(matricula);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Matr�cula realizada com sucesso!";
                return RedirectToAction(nameof(Index));
            }
            
            ViewData["AlunoId"] = new SelectList(_context.Alunos, "Id", "Nome", matricula.AlunoId);
            ViewData["CursoId"] = new SelectList(_context.Cursos, "Id", "Titulo", matricula.CursoId);
            return View(matricula);
        }

        // GET: Matriculas/Edit/5
        public async Task<IActionResult> Edit(int? alunoId, int? cursoId)
        {
            if (alunoId == null || cursoId == null)
            {
                return NotFound();
            }

            var matricula = await _context.Matriculas
                .Include(m => m.Aluno)
                .Include(m => m.Curso)
                .FirstOrDefaultAsync(m => m.AlunoId == alunoId && m.CursoId == cursoId);
                
            if (matricula == null)
            {
                return NotFound();
            }
            
            // Adicionar nomes para exibi��o na view
            ViewData["AlunoNome"] = matricula.Aluno?.Nome;
            ViewData["CursoTitulo"] = matricula.Curso?.Titulo;
            
            return View(matricula);
        }

        // POST: Matriculas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int alunoId, int cursoId, [Bind("AlunoId,CursoId,Data,PrecoPago,Status,Progresso,NotaFinal")] Matricula matricula)
        {
            if (alunoId != matricula.AlunoId || cursoId != matricula.CursoId)
            {
                return NotFound();
            }

            // Valida��o para o status Conclu�do exigir Progresso = 100
            if (matricula.Status == StatusMatricula.Concluido && matricula.Progresso < 100)
            {
                ModelState.AddModelError("Status", "O status Conclu�do s� pode ser selecionado se o progresso for 100%.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(matricula);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Matr�cula atualizada com sucesso!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MatriculaExists(matricula.AlunoId, matricula.CursoId))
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
            
            // Recuperar informa��es do aluno e curso em caso de erro
            var aluno = await _context.Alunos.FindAsync(matricula.AlunoId);
            var curso = await _context.Cursos.FindAsync(matricula.CursoId);
            ViewData["AlunoNome"] = aluno?.Nome;
            ViewData["CursoTitulo"] = curso?.Titulo;
            
            return View(matricula);
        }

        // GET: Matriculas/Delete/5
        public async Task<IActionResult> Delete(int? alunoId, int? cursoId)
        {
            if (alunoId == null || cursoId == null)
            {
                return NotFound();
            }

            var matricula = await _context.Matriculas
                .Include(m => m.Aluno)
                .Include(m => m.Curso)
                .FirstOrDefaultAsync(m => m.AlunoId == alunoId && m.CursoId == cursoId);
                
            if (matricula == null)
            {
                return NotFound();
            }

            return View(matricula);
        }

        // POST: Matriculas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int alunoId, int cursoId)
        {
            var matricula = await _context.Matriculas
                .FirstOrDefaultAsync(m => m.AlunoId == alunoId && m.CursoId == cursoId);
                
            if (matricula != null)
            {
                _context.Matriculas.Remove(matricula);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Matr�cula cancelada com sucesso!";
            }
            
            return RedirectToAction(nameof(Index));
        }
        
        // GET: Matriculas/MatriculasPorAluno/5
        public async Task<IActionResult> MatriculasPorAluno(int? id)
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

            // Primeiro, obtenha os IDs dos cursos em que o aluno j� est� matriculado
            var cursoIds = aluno.Matriculas.Select(m => m.CursoId).ToList();
            
            // Depois, obtenha os cursos que n�o est�o na lista de IDs
            var cursosDisponiveis = await _context.Cursos
                .Where(c => !cursoIds.Contains(c.Id))
                .ToListAsync();

            ViewData["CursosDisponiveis"] = new MultiSelectList(cursosDisponiveis, "Id", "Titulo");
            ViewData["AlunoId"] = id;
            ViewData["NomeAluno"] = aluno.Nome;

            return View(aluno.Matriculas.ToList());
        }
        
        // POST: Matriculas/MatricularMultiplosCursos
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MatricularMultiplosCursos(int alunoId, int[] cursosIds, decimal precoPago)
        {
            if (cursosIds == null || cursosIds.Length == 0)
            {
                TempData["ErrorMessage"] = "Selecione pelo menos um curso para realizar a matr�cula.";
                return RedirectToAction("MatriculasPorAluno", new { id = alunoId });
            }

            foreach (var cursoId in cursosIds)
            {
                // Verificar se j� existe esta matr�cula
                var existeMatricula = await _context.Matriculas
                    .AnyAsync(m => m.AlunoId == alunoId && m.CursoId == cursoId);

                if (!existeMatricula)
                {
                    var matricula = new Matricula
                    {
                        AlunoId = alunoId,
                        CursoId = cursoId,
                        Data = DateTime.UtcNow,
                        PrecoPago = precoPago,
                        Status = StatusMatricula.Ativo,
                        Progresso = 0
                    };

                    _context.Add(matricula);
                }
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Matr�culas realizadas com sucesso!";
            return RedirectToAction("MatriculasPorAluno", new { id = alunoId });
        }

        private bool MatriculaExists(int alunoId, int cursoId)
        {
            return _context.Matriculas.Any(e => e.AlunoId == alunoId && e.CursoId == cursoId);
        }
    }
}
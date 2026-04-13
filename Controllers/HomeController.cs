using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Plataforma_EAD.Data;
using Plataforma_EAD.Models;

namespace Plataforma_EAD.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Obter estatísticas para exibir na página inicial
            ViewData["TotalAlunos"] = await _context.Alunos.CountAsync();
            ViewData["TotalCursos"] = await _context.Cursos.CountAsync();
            ViewData["TotalMatriculas"] = await _context.Matriculas.CountAsync();
            
            // Obter cursos mais populares (com mais matrículas) incluindo as matrículas
            var cursosMaisPopulares = await _context.Cursos
                .Include(c => c.Matriculas)
                .OrderByDescending(c => c.Matriculas.Count)
                .Take(5)
                .ToListAsync();
                
            return View(cursosMaisPopulares);
        }

        [Authorize]
        public async Task<IActionResult> Dashboard()
        {
            // Estatísticas gerais
            ViewData["TotalAlunos"] = await _context.Alunos.CountAsync();
            ViewData["TotalCursos"] = await _context.Cursos.CountAsync();
            ViewData["TotalMatriculas"] = await _context.Matriculas.CountAsync();
            ViewData["ReceitaTotal"] = await _context.Matriculas.SumAsync(m => m.PrecoPago);
            
            // Status das matrículas para gráfico de pizza
            var statusMatriculas = await _context.Matriculas
                .GroupBy(m => m.Status)
                .Select(g => new { Status = g.Key.ToString(), Count = g.Count() })
                .ToListAsync();
            ViewData["StatusMatriculas"] = System.Text.Json.JsonSerializer.Serialize(statusMatriculas);
            
            // Matrículas por mês (últimos 12 meses) para gráfico de linha
            var dataLimite = DateTime.UtcNow.AddMonths(-12);
            var matriculasPorMesRaw = await _context.Matriculas
                .Where(m => m.Data >= dataLimite)
                .GroupBy(m => new { m.Data.Year, m.Data.Month })
                .Select(g => new { 
                    Year = g.Key.Year,
                    Month = g.Key.Month, 
                    Count = g.Count(),
                    Receita = g.Sum(m => m.PrecoPago)
                })
                .ToListAsync();
            
            var matriculasPorMes = matriculasPorMesRaw
                .OrderBy(g => g.Year).ThenBy(g => g.Month)
                .Select(g => new { 
                    Mes = $"{g.Month:D2}/{g.Year}", 
                    g.Count,
                    g.Receita
                })
                .ToList();
            ViewData["MatriculasPorMes"] = System.Text.Json.JsonSerializer.Serialize(matriculasPorMes);
            
            // Cursos mais populares para gráfico de barras
            var cursosPopulares = await _context.Cursos
                .Include(c => c.Matriculas)
                .OrderByDescending(c => c.Matriculas.Count)
                .Take(10)
                .Select(c => new { Titulo = c.Titulo, Matriculas = c.Matriculas.Count })
                .ToListAsync();
            ViewData["CursosPopulares"] = System.Text.Json.JsonSerializer.Serialize(cursosPopulares);
            
            // Receita por curso
            var receitaPorCurso = await _context.Cursos
                .Include(c => c.Matriculas)
                .OrderByDescending(c => c.Matriculas.Sum(m => m.PrecoPago))
                .Take(10)
                .Select(c => new { Titulo = c.Titulo, Receita = c.Matriculas.Sum(m => m.PrecoPago) })
                .ToListAsync();
            ViewData["ReceitaPorCurso"] = System.Text.Json.JsonSerializer.Serialize(receitaPorCurso);
            
            // Progresso médio por curso
            var progressoPorCurso = await _context.Cursos
                .Include(c => c.Matriculas)
                .Where(c => c.Matriculas.Any())
                .Select(c => new { 
                    Titulo = c.Titulo, 
                    ProgressoMedio = c.Matriculas.Average(m => m.Progresso) 
                })
                .OrderByDescending(c => c.ProgressoMedio)
                .Take(10)
                .ToListAsync();
            ViewData["ProgressoPorCurso"] = System.Text.Json.JsonSerializer.Serialize(progressoPorCurso);
            
            // Alunos mais ativos (mais matrículas)
            var alunosAtivos = await _context.Alunos
                .Include(a => a.Matriculas)
                .OrderByDescending(a => a.Matriculas.Count)
                .Take(5)
                .Select(a => new { Nome = a.Nome, Matriculas = a.Matriculas.Count })
                .ToListAsync();
            ViewData["AlunosAtivos"] = System.Text.Json.JsonSerializer.Serialize(alunosAtivos);

            // Matrículas recentes
            var matriculasRecentes = await _context.Matriculas
                .Include(m => m.Aluno)
                .Include(m => m.Curso)
                .OrderByDescending(m => m.Data)
                .Take(5)
                .ToListAsync();
            
            return View(matriculasRecentes);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

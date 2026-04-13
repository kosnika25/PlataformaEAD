using Microsoft.EntityFrameworkCore;
using Plataforma_EAD.Models;

namespace Plataforma_EAD.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider, bool forceReset = false)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                // Se forceReset é true, limpa todos os dados usando SQL direto
                if (forceReset)
                {
                    await context.Database.ExecuteSqlRawAsync("DELETE FROM \"Matriculas\"");
                    await context.Database.ExecuteSqlRawAsync("DELETE FROM \"Alunos\"");
                    await context.Database.ExecuteSqlRawAsync("DELETE FROM \"Cursos\"");
                    // Reset das sequences (IDs)
                    await context.Database.ExecuteSqlRawAsync("ALTER SEQUENCE \"Alunos_Id_seq\" RESTART WITH 1");
                    await context.Database.ExecuteSqlRawAsync("ALTER SEQUENCE \"Cursos_Id_seq\" RESTART WITH 1");
                }
                
                // Verifica se já existem alunos no banco de dados
                if (await context.Alunos.AnyAsync())
                {
                    return; // O banco de dados já foi populado
                }

                // Adiciona muitos alunos para demonstração
                var alunos = new Aluno[]
                {
                    new Aluno { Nome = "Maria Silva", Email = "maria.silva@exemplo.com", Telefone = "(11) 98765-4321" },
                    new Aluno { Nome = "João Santos", Email = "joao.santos@exemplo.com", Telefone = "(11) 91234-5678" },
                    new Aluno { Nome = "Ana Oliveira", Email = "ana.oliveira@exemplo.com", Telefone = "(21) 99876-5432" },
                    new Aluno { Nome = "Pedro Costa", Email = "pedro.costa@exemplo.com", Telefone = "(31) 98765-1234" },
                    new Aluno { Nome = "Carla Souza", Email = "carla.souza@exemplo.com", Telefone = "(41) 99999-8888" },
                    new Aluno { Nome = "Lucas Ferreira", Email = "lucas.ferreira@exemplo.com", Telefone = "(11) 97654-3210" },
                    new Aluno { Nome = "Juliana Lima", Email = "juliana.lima@exemplo.com", Telefone = "(21) 96543-2109" },
                    new Aluno { Nome = "Rafael Almeida", Email = "rafael.almeida@exemplo.com", Telefone = "(31) 95432-1098" },
                    new Aluno { Nome = "Fernanda Rodrigues", Email = "fernanda.rodrigues@exemplo.com", Telefone = "(41) 94321-0987" },
                    new Aluno { Nome = "Bruno Martins", Email = "bruno.martins@exemplo.com", Telefone = "(51) 93210-9876" },
                    new Aluno { Nome = "Camila Pereira", Email = "camila.pereira@exemplo.com", Telefone = "(11) 92109-8765" },
                    new Aluno { Nome = "Diego Nascimento", Email = "diego.nascimento@exemplo.com", Telefone = "(21) 91098-7654" },
                    new Aluno { Nome = "Patrícia Gomes", Email = "patricia.gomes@exemplo.com", Telefone = "(31) 90987-6543" },
                    new Aluno { Nome = "Thiago Ribeiro", Email = "thiago.ribeiro@exemplo.com", Telefone = "(41) 89876-5432" },
                    new Aluno { Nome = "Amanda Cardoso", Email = "amanda.cardoso@exemplo.com", Telefone = "(51) 88765-4321" },
                    new Aluno { Nome = "Felipe Barbosa", Email = "felipe.barbosa@exemplo.com", Telefone = "(11) 87654-3210" },
                    new Aluno { Nome = "Larissa Mendes", Email = "larissa.mendes@exemplo.com", Telefone = "(21) 86543-2109" },
                    new Aluno { Nome = "Gustavo Araújo", Email = "gustavo.araujo@exemplo.com", Telefone = "(31) 85432-1098" },
                    new Aluno { Nome = "Isabela Correia", Email = "isabela.correia@exemplo.com", Telefone = "(41) 84321-0987" },
                    new Aluno { Nome = "Vinícius Castro", Email = "vinicius.castro@exemplo.com", Telefone = "(51) 83210-9876" },
                    new Aluno { Nome = "Beatriz Moreira", Email = "beatriz.moreira@exemplo.com", Telefone = "(11) 82109-8765" },
                    new Aluno { Nome = "Leonardo Dias", Email = "leonardo.dias@exemplo.com", Telefone = "(21) 81098-7654" },
                    new Aluno { Nome = "Mariana Teixeira", Email = "mariana.teixeira@exemplo.com", Telefone = "(31) 80987-6543" },
                    new Aluno { Nome = "André Carvalho", Email = "andre.carvalho@exemplo.com", Telefone = "(41) 79876-5432" },
                    new Aluno { Nome = "Gabriela Azevedo", Email = "gabriela.azevedo@exemplo.com", Telefone = "(51) 78765-4321" }
                };
                
                await context.Alunos.AddRangeAsync(alunos);
                await context.SaveChangesAsync();

                // Adiciona muitos cursos para demonstração
                var cursos = new Curso[]
                {
                    new Curso { 
                        Titulo = "Introdução à Programação C#", 
                        Descricao = "Curso básico de programação utilizando C#. Aprenda os fundamentos da linguagem, variáveis, loops, condicionais e muito mais.", 
                        PrecoBase = 599.90M, 
                        CargaHoraria = 40 
                    },
                    new Curso { 
                        Titulo = "Banco de Dados PostgreSQL", 
                        Descricao = "Aprenda os fundamentos de SQL e PostgreSQL. Crie tabelas, queries complexas, índices e otimização de performance.", 
                        PrecoBase = 499.90M, 
                        CargaHoraria = 30 
                    },
                    new Curso { 
                        Titulo = "ASP.NET Core MVC", 
                        Descricao = "Desenvolvimento web com ASP.NET Core MVC. Crie aplicações web modernas, seguras e escaláveis.", 
                        PrecoBase = 799.90M, 
                        CargaHoraria = 60 
                    },
                    new Curso { 
                        Titulo = "JavaScript Avançado", 
                        Descricao = "Conceitos avançados de JavaScript e ES6+. Async/await, Promises, módulos, classes e muito mais.", 
                        PrecoBase = 649.90M, 
                        CargaHoraria = 45 
                    },
                    new Curso { 
                        Titulo = "API REST com .NET", 
                        Descricao = "Criação de APIs REST utilizando .NET. Autenticação JWT, documentação Swagger, versionamento.", 
                        PrecoBase = 699.90M, 
                        CargaHoraria = 50 
                    },
                    new Curso { 
                        Titulo = "React.js do Zero ao Avançado", 
                        Descricao = "Aprenda React.js desde o básico até conceitos avançados. Hooks, Context API, Redux e muito mais.", 
                        PrecoBase = 749.90M, 
                        CargaHoraria = 55 
                    },
                    new Curso { 
                        Titulo = "Python para Data Science", 
                        Descricao = "Use Python para análise de dados, visualização e machine learning com Pandas, NumPy e Scikit-learn.", 
                        PrecoBase = 899.90M, 
                        CargaHoraria = 70 
                    },
                    new Curso { 
                        Titulo = "Docker e Kubernetes", 
                        Descricao = "Containerização e orquestração de aplicações. Deploy em cloud, CI/CD e microserviços.", 
                        PrecoBase = 849.90M, 
                        CargaHoraria = 50 
                    },
                    new Curso { 
                        Titulo = "Angular Completo", 
                        Descricao = "Desenvolvimento frontend com Angular. Components, services, routing, forms e integração com APIs.", 
                        PrecoBase = 699.90M, 
                        CargaHoraria = 60 
                    },
                    new Curso { 
                        Titulo = "Node.js e Express", 
                        Descricao = "Backend com Node.js e Express. APIs, middlewares, autenticação e integração com bancos de dados.", 
                        PrecoBase = 599.90M, 
                        CargaHoraria = 45 
                    },
                    new Curso { 
                        Titulo = "TypeScript Essencial", 
                        Descricao = "Domine TypeScript para desenvolvimento frontend e backend. Tipagem, interfaces, generics.", 
                        PrecoBase = 449.90M, 
                        CargaHoraria = 30 
                    },
                    new Curso { 
                        Titulo = "Git e GitHub Profissional", 
                        Descricao = "Controle de versão avançado. Branching, merging, pull requests, Git Flow e boas práticas.", 
                        PrecoBase = 299.90M, 
                        CargaHoraria = 20 
                    },
                    new Curso { 
                        Titulo = "Machine Learning com Python", 
                        Descricao = "Algoritmos de ML, redes neurais, deep learning com TensorFlow e PyTorch.", 
                        PrecoBase = 999.90M, 
                        CargaHoraria = 80 
                    },
                    new Curso { 
                        Titulo = "Vue.js 3 Masterclass", 
                        Descricao = "Framework Vue.js 3 completo. Composition API, Vuex, Vue Router e Nuxt.js.", 
                        PrecoBase = 649.90M, 
                        CargaHoraria = 50 
                    },
                    new Curso { 
                        Titulo = "AWS Cloud Practitioner", 
                        Descricao = "Fundamentos de AWS. EC2, S3, RDS, Lambda, IAM e preparação para certificação.", 
                        PrecoBase = 799.90M, 
                        CargaHoraria = 45 
                    }
                };
                
                await context.Cursos.AddRangeAsync(cursos);
                await context.SaveChangesAsync();

                // Recarrega os alunos e cursos para obter os IDs reais do banco
                var alunosSalvos = await context.Alunos.ToListAsync();
                var cursosSalvos = await context.Cursos.ToListAsync();

                var random = new Random(42); // Seed fixo para reprodutibilidade
                var matriculas = new List<Matricula>();
                var statusOptions = new[] { StatusMatricula.Ativo, StatusMatricula.Concluido, StatusMatricula.Cancelado };
                var statusWeights = new[] { 0.6, 0.3, 0.1 }; // 60% ativo, 30% concluído, 10% cancelado

                // Gera matrículas variadas para os últimos 12 meses
                for (int i = 0; i < alunosSalvos.Count; i++)
                {
                    var aluno = alunosSalvos[i];
                    
                    // Cada aluno terá de 1 a 4 matrículas
                    int numMatriculas = random.Next(1, 5);
                    var cursosUsados = new HashSet<int>();

                    for (int m = 0; m < numMatriculas; m++)
                    {
                        int cursoIndex;
                        do
                        {
                            cursoIndex = random.Next(0, cursosSalvos.Count);
                        } while (cursosUsados.Contains(cursoIndex));
                        cursosUsados.Add(cursoIndex);
                        
                        var curso = cursosSalvos[cursoIndex];

                        // Determina status baseado nos pesos
                        double rand = random.NextDouble();
                        StatusMatricula status;
                        if (rand < statusWeights[0])
                            status = StatusMatricula.Ativo;
                        else if (rand < statusWeights[0] + statusWeights[1])
                            status = StatusMatricula.Concluido;
                        else
                            status = StatusMatricula.Cancelado;

                        // Data de matrícula nos últimos 365 dias
                        int diasAtras = random.Next(1, 366);
                        var dataMatricula = DateTime.UtcNow.AddDays(-diasAtras);

                        // Progresso baseado no status e tempo
                        int progresso;
                        decimal? notaFinal = null;
                        
                        if (status == StatusMatricula.Concluido)
                        {
                            progresso = 100;
                            notaFinal = Math.Round((decimal)(random.NextDouble() * 3 + 7), 1); // Nota entre 7.0 e 10.0
                        }
                        else if (status == StatusMatricula.Cancelado)
                        {
                            progresso = random.Next(5, 50);
                        }
                        else
                        {
                            // Progresso proporcional ao tempo desde a matrícula
                            progresso = Math.Min(95, random.Next(10, Math.Max(15, diasAtras / 3)));
                        }

                        // Preço com desconto aleatório de 0% a 20%
                        decimal precoBase = curso.PrecoBase;
                        decimal desconto = (decimal)(random.NextDouble() * 0.2);
                        decimal precoPago = Math.Round(precoBase * (1 - desconto), 2);

                        matriculas.Add(new Matricula
                        {
                            AlunoId = aluno.Id,
                            CursoId = curso.Id,
                            Data = dataMatricula,
                            PrecoPago = precoPago,
                            Status = status,
                            Progresso = progresso,
                            NotaFinal = notaFinal
                        });
                    }
                }
                
                await context.Matriculas.AddRangeAsync(matriculas);
                await context.SaveChangesAsync();
            }
        }
    }
}
using ExemploExplorando.Models;

Pessoa p1 = new Pessoa(nome: "Leonardo", sobrenome: "Buta");


Pessoa p2 = new Pessoa(nome: "Camile", sobrenome: "Lopes");


Curso cursoDeIngles = new Curso();
cursoDeIngles.Nome = "Ingles";
cursoDeIngles.Alunos = new List<Pessoa>();

cursoDeIngles.AdicionarAluno(p1);

cursoDeIngles.AdicionarAluno(p2);
cursoDeIngles.ListarAlunos();



















// Pessoa p1 = new Pessoa();
// p1.Nome = "Leonardo";
// p1.Sobrenome = "Buta";
// p1.Idade = 37;
// p1.Apresentar();


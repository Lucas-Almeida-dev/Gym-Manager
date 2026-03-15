-- Cria banco e tabelas
CREATE DATABASE IF NOT EXISTS bd_academia;
USE bd_academia;
CREATE TABLE IF NOT EXISTS usuarios (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nome VARCHAR(100),
  email VARCHAR(100) UNIQUE,
  senha VARCHAR(100),
  tipo ENUM('Aluno','Instrutor')
);
CREATE TABLE IF NOT EXISTS alunos (
  id INT AUTO_INCREMENT PRIMARY KEY,
  nome VARCHAR(100),
  peso_atual DECIMAL(5,2),
  meta_peso DECIMAL(5,2),
  imc DECIMAL(4,1)
);
CREATE TABLE IF NOT EXISTS treinos (
  id INT AUTO_INCREMENT PRIMARY KEY,
  id_aluno INT,
  dia_semana VARCHAR(20),
  descricao VARCHAR(255),
  FOREIGN KEY (id_aluno) REFERENCES alunos(id) ON DELETE CASCADE
);
-- Dados de exemplo (mínimo 3 cadastros de alunos)
INSERT INTO usuarios (nome, email, senha, tipo) VALUES
('Mateus Alves','mateus@exemplo.com','1234','Aluno'),
('Ana Silva','ana@exemplo.com','1234','Aluno'),
('Carlos Instrutor','carlos@exemplo.com','admin','Instrutor');

INSERT INTO alunos (nome, peso_atual, meta_peso, imc) VALUES
('Mateus Alves',75.00,72.00,23.5),
('Ana Silva',62.50,60.00,22.1),
('Joao Pereira',82.00,78.00,26.3);

INSERT INTO treinos (id_aluno, dia_semana, descricao) VALUES
(1,'Segunda','Peito e Tríceps'),
(1,'Quarta','Costas e Bíceps'),
(1,'Sexta','Pernas e Abdômen'),
(2,'Terça','Cardio + Core'),
(2,'Quinta','Full Body leve'),
(3,'Segunda','Força: Pernas');

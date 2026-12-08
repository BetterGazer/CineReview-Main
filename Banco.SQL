/*Decidi usar o MySQL Workbench, por isso mudei alguams coisas no código.*/

CREATE DATABASE cinereview;
USE cinereview;

CREATE TABLE Midias (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Titulo VARCHAR(200) NOT NULL,
    TipoMidia VARCHAR(50) NOT NULL,
    AnoLancamento INT NULL,
    Autor VARCHAR(150) NULL,
    QuantidadeTemporadas INT NULL,
    CONSTRAINT CK_Midias_TipoMidia
        CHECK (TipoMidia IN ('Filme', 'Livro', 'Serie'))
);

CREATE TABLE Reviews (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nota INT NOT NULL,
    Descricao TEXT NOT NULL,
    MidiaId INT NOT NULL,

    CONSTRAINT CK_Reviews_Nota
        CHECK (Nota BETWEEN 0 AND 10),

    CONSTRAINT FK_Reviews_Midias
        FOREIGN KEY (MidiaId) REFERENCES Midias(Id)
        ON DELETE CASCADE
);


-- =============================================
-- Banco de Dados: Achados e Perdidos - ETECVAV
-- Execute este script no SQL Server Management Studio (SSMS)
-- =============================================
IF DB_ID('AchadosPerdidos') IS NULL
    CREATE DATABASE AchadosPerdidos;
GO

USE AchadosPerdidos;
GO

-- Tabela dos itens encontrados na escola
CREATE TABLE Itens (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    Descricao     VARCHAR(100) NOT NULL,
    Categoria     VARCHAR(30)  NOT NULL,
    Local         VARCHAR(80)  NOT NULL,   -- onde o item foi encontrado
    EncontradoPor VARCHAR(80)  NOT NULL,   -- quem encontrou
    DataAchado    DATE         NOT NULL,
    Status        VARCHAR(20)  NOT NULL DEFAULT 'Disponível'  -- Disponível ou Retirado
);
GO

-- Tabela das retiradas: quem retirou e quando
CREATE TABLE Retiradas (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    ItemId       INT          NOT NULL,
    NomeRetirou  VARCHAR(80)  NOT NULL,
    Documento    VARCHAR(30)  NOT NULL,
    DataRetirada DATETIME     NOT NULL DEFAULT GETDATE(),
    Observacao   VARCHAR(200) NULL,
    CONSTRAINT FK_Retiradas_Itens FOREIGN KEY (ItemId) REFERENCES Itens(Id)
);
GO

-- Dados de exemplo
INSERT INTO Itens (Descricao, Categoria, Local, EncontradoPor, DataAchado, Status) VALUES
('Casaco azul marinho', 'Roupa',       'Pátio',           'Dona Maria (limpeza)', '2026-10-20', 'Disponível'),
('Garrafa térmica preta','Outros',     'Refeitório',      'Prof. Carlos',         '2026-10-22', 'Disponível'),
('Calculadora científica','Material',  'Laboratório 3',   'Aluno do 2º DS',       '2026-10-25', 'Disponível'),
('Fone de ouvido branco','Eletrônico', 'Biblioteca',      'Bibliotecária Ana',    '2026-10-27', 'Disponível');
GO

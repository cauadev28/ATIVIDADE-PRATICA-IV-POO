-- Criar Banco de Dados
CREATE DATABASE EstacionamentoDB;
GO

USE EstacionamentoDB;
GO

-- Tabela de Veiculos
CREATE TABLE Veiculos (
    Placa VARCHAR(10) PRIMARY KEY,
    Modelo VARCHAR(50) NOT NULL,
    Cor VARCHAR(30) NOT NULL,
    Tipo INT NOT NULL -- 1 = Carro, 2 = Moto, 3 = Caminhao
);

-- Tabela de Tickets
CREATE TABLE Tickets (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PlacaVeiculo VARCHAR(10) FOREIGN KEY REFERENCES Veiculos(Placa),
    DataEntrada DATETIME NOT NULL,
    DataSaida DATETIME NULL,
    Vaga VARCHAR(10) NOT NULL,
    ValorTotal DECIMAL(18,2) NULL,
    Status VARCHAR(20) NOT NULL -- 'Aberto', 'Pago'
);

-- Tabela de Pagamentos
CREATE TABLE Pagamentos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    TicketId INT FOREIGN KEY REFERENCES Tickets(Id),
    TipoPagamento INT NOT NULL, -- 1 = Dinheiro, 2 = Cartao
    ValorPago DECIMAL(18,2) NOT NULL,
    DataPagamento DATETIME NOT NULL
);

-- =====================================================
-- SCRIPT COM TRANSAÇÃO - KRT BANK
-- =====================================================

BEGIN TRY
    BEGIN TRANSACTION;

    -- Criar banco (se não existir)
    IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'KRTBank')
    BEGIN
        CREATE DATABASE KRTBank;
        PRINT 'Banco KRTBank criado.';
    END

    USE KRTBank;

    -- Criar tabela (se não existir)
    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Accounts' AND xtype='U')
    BEGIN
        CREATE TABLE Accounts (
            Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
            FullName NVARCHAR(200) NOT NULL,
            Cpf NVARCHAR(11) NOT NULL,
            Status INT NOT NULL,
            CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
            UpdatedAt DATETIME2 NULL,
            
            CONSTRAINT UQ_Accounts_Cpf UNIQUE (Cpf),
            CONSTRAINT CK_Accounts_Status CHECK (Status IN (1, 2))
        );

        CREATE INDEX IX_Accounts_FullName ON Accounts(FullName);
        
        PRINT 'Tabela Accounts criada.';
    END

    COMMIT TRANSACTION;
    PRINT 'Script executado com sucesso!';
    
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT 'Erro: ' + ERROR_MESSAGE();
END CATCH
GO
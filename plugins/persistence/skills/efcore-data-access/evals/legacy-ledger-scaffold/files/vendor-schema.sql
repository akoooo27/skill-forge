CREATE TABLE finance.PostingLine (
    LedgerId bigint NOT NULL,
    LineNo int NOT NULL,
    AccountCode varchar(18) NOT NULL,
    FiscalMonth date NOT NULL,
    Amount decimal(19,4) NOT NULL,
    CONSTRAINT PK_PostingLine PRIMARY KEY (LedgerId, LineNo)
);
GO
CREATE VIEW finance.vw_AccountMonthlyAmount AS
    SELECT LedgerId, AccountCode, FiscalMonth, SUM(Amount) AS Total
    FROM finance.PostingLine
    GROUP BY LedgerId, AccountCode, FiscalMonth;
GO
-- Sample: the real view can return ledger 991, account CASH, for two fiscal months.
-- This excerpt has no view key metadata or authorization to change the vendor schema.

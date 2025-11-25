-- Transaction Related Stored Procedures

CREATE OR ALTER PROCEDURE GetArtworkTransaction
    @ArtworkId UNIQUEIDENTIFIER
AS
BEGIN
    SELECT 
        TransactionId, ArtworkId, BuyerId, SellerId, Amount, TransactionDate, 
        Status, PaymentMethod, TransactionReference, PaymentOrderId, UpiId, 
        IsPaymentConfirmed, PaymentNote, InvoiceNumber, InvoicePdf, PdfFilePath, 
        IsInvoiceSent, InvoiceSentDate, PaymentDeadline
    FROM Transactions 
    WHERE ArtworkId = @ArtworkId
END
GO

CREATE OR ALTER PROCEDURE GetUserSales
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SELECT 
        TransactionId, ArtworkId, BuyerId, SellerId, Amount, TransactionDate, 
        Status, PaymentMethod, TransactionReference, PaymentOrderId, UpiId, 
        IsPaymentConfirmed, PaymentNote, InvoiceNumber, InvoicePdf, PdfFilePath, 
        IsInvoiceSent, InvoiceSentDate, PaymentDeadline
    FROM Transactions 
    WHERE SellerId = @UserId
END
GO

CREATE OR ALTER PROCEDURE GetUserPurchases
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SELECT 
        TransactionId, ArtworkId, BuyerId, SellerId, Amount, TransactionDate, 
        Status, PaymentMethod, TransactionReference, PaymentOrderId, UpiId, 
        IsPaymentConfirmed, PaymentNote, InvoiceNumber, InvoicePdf, PdfFilePath, 
        IsInvoiceSent, InvoiceSentDate, PaymentDeadline
    FROM Transactions 
    WHERE BuyerId = @UserId
END
GO

CREATE OR ALTER PROCEDURE GetTransactionByInvoice
    @InvoiceNumber NVARCHAR(50)
AS
BEGIN
    SELECT 
        TransactionId, ArtworkId, BuyerId, SellerId, Amount, TransactionDate, 
        Status, PaymentMethod, TransactionReference, PaymentOrderId, UpiId, 
        IsPaymentConfirmed, PaymentNote, InvoiceNumber, InvoicePdf, PdfFilePath, 
        IsInvoiceSent, InvoiceSentDate, PaymentDeadline
    FROM Transactions 
    WHERE InvoiceNumber = @InvoiceNumber
END
GO

CREATE OR ALTER PROCEDURE GetCompletedTransactions
AS
BEGIN
    SELECT 
        TransactionId, ArtworkId, BuyerId, SellerId, Amount, TransactionDate, 
        Status, PaymentMethod, TransactionReference, PaymentOrderId, UpiId, 
        IsPaymentConfirmed, PaymentNote, InvoiceNumber, InvoicePdf, PdfFilePath, 
        IsInvoiceSent, InvoiceSentDate, PaymentDeadline
    FROM Transactions 
    WHERE Status = 1 AND (InvoicePdf IS NULL OR LEN(InvoicePdf) = 0)
END
GO
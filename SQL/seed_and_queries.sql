INSERT INTO Contacts (Name, Email, Phone)
VALUES (N'Іван Петренко', 'ivan@test.com', '099-111-22-33');

SELECT Id, Name, Email, Phone
FROM Contacts
WHERE Name LIKE N'%Іван%';

UPDATE Contacts
SET Phone = '099-000-11-22'
WHERE Id = 1;
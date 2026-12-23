# SQL notes
> Учебная БД: PracticeDB. Скрипт создания — `init.sql`.
> Все запросы выполнялись в SSMS.

## Task 01 - Создание базы и таблиц
### Запрос
IF DB_ID('PracticeDB') IS NOT NULL
BEGIN
    ALTER DATABASE PracticeDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE PracticeDB;
END
GO
CREATE DATABASE PracticeDB;
GO
USE PracticeDB;
GO
CREATE TABLE Departments (
    DepartmentId   INT PRIMARY KEY IDENTITY(1,1),
    DepartmentName NVARCHAR(100) NOT NULL
);
CREATE TABLE Employees (
    EmployeeId   INT PRIMARY KEY IDENTITY(1,1),
    EmployeeName NVARCHAR(100) NOT NULL,
    Salary       DECIMAL(10,2) NOT NULL,
    HireDate     DATE NOT NULL,
    DepartmentId INT NOT NULL,
    ManagerId    INT NULL,
    CONSTRAINT FK_Employees_Departments FOREIGN KEY (DepartmentId)
        REFERENCES Departments(DepartmentId),
    CONSTRAINT FK_Employees_Manager FOREIGN KEY (ManagerId)
        REFERENCES Employees(EmployeeId)
);
CREATE TABLE Projects (
    ProjectId   INT PRIMARY KEY IDENTITY(1,1),
    ProjectName NVARCHAR(100) NOT NULL,
    StartDate   DATE NOT NULL
);
CREATE TABLE EmployeeProjects (
    EmployeeId INT NOT NULL,
    ProjectId  INT NOT NULL,
    Hours      INT NOT NULL DEFAULT 0,
    CONSTRAINT PK_EmployeeProjects PRIMARY KEY (EmployeeId, ProjectId),
    CONSTRAINT FK_EP_Employees FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId),
    CONSTRAINT FK_EP_Projects  FOREIGN KEY (ProjectId)  REFERENCES Projects(ProjectId)
);
GO
### Результат
Выполнение команд успешно завершено.

## Task 02 - INSERT: заполнение данными
### Запрос
INSERT INTO Departments (DepartmentName) VALUES
    (N'Разработка'),
    (N'Аналитика'),
    (N'Тестирование'),
    (N'Менеджмент');
GO
INSERT INTO Employees (EmployeeName, Salary, HireDate, DepartmentId, ManagerId) VALUES
    (N'Анна Иванова',    65000, '2020-03-15', 1, NULL),
    (N'Пётр Сидоров',    72000, '2019-07-01', 1, NULL),
    (N'Мария Кузнецова', 55000, '2021-11-20', 1, NULL),
    (N'Иван Петров',     48000, '2023-02-10', 1, NULL),
    (N'Ольга Смирнова',  61000, '2020-09-05', 2, NULL),
    (N'Дмитрий Орлов',   58000, '2022-04-18', 2, NULL),
    (N'Елена Волкова',   52000, '2023-06-01', 2, NULL),
    (N'Сергей Морозов',  45000, '2021-12-12', 3, NULL),
    (N'Наталья Соколова',43000, '2024-01-15', 3, NULL),
    (N'Алексей Лебедев', 90000, '2018-05-25', 4, NULL);
GO
UPDATE Employees SET ManagerId = 1  WHERE EmployeeId = 4;
UPDATE Employees SET ManagerId = 2  WHERE EmployeeId = 3;
UPDATE Employees SET ManagerId = 5  WHERE EmployeeId = 6;
UPDATE Employees SET ManagerId = 10 WHERE EmployeeId = 9;
GO
INSERT INTO Projects (ProjectName, StartDate) VALUES
    (N'CRM System',      '2023-01-10'),
    (N'Mobile App',      '2023-05-01'),
    (N'Data Warehouse',  '2022-11-20'),
    (N'AI Assistant',    '2024-02-01'),
    (N'Legacy Refactor', '2021-06-15');
GO
INSERT INTO EmployeeProjects (EmployeeId, ProjectId, Hours) VALUES
    (1, 1, 120), (1, 3, 80),
    (2, 1, 150), (2, 4, 60),
    (3, 2, 100), (4, 2, 90),
    (4, 5, 40),  (5, 3, 110),
    (6, 3, 70),  (6, 4, 50),
    (7, 2, 95),  (8, 5, 130),
    (10, 4, 200),(10, 1, 30);
GO
### Результат
(затронуто строк: 4)

(затронуто строк: 10)

(затронута одна строка)

(затронута одна строка)

(затронута одна строка)

(затронута одна строка)

(затронуто строк: 5)

(затронуто строк: 14)

## Task 03 - SELECT + WHERE: базовые выборки
### Запрос
SELECT * FROM Employees 
WHERE ISNULL(Salary, 0) > 50000;

SELECT * FROM Employees 
WHERE YEAR(ISNULL(HireDate, '1900-01-01')) = 2023;

SELECT * FROM Employees 
WHERE ISNULL(EmployeeName, '') LIKE N'А%';

SELECT * FROM Employees 
WHERE ISNULL(DepartmentId, 0) = 2;

SELECT * FROM Employees 
WHERE ISNULL(Salary, 0) BETWEEN 40000 AND 60000;

### Результат
EmployeeId  EmployeeName                                                                                         Salary                                  HireDate   DepartmentId ManagerId
----------- ---------------------------------------------------------------------------------------------------- --------------------------------------- ---------- ------------ -----------
1           Анна Иванова                                                                                         65000.00                                2020-03-15 1            NULL
2           Пётр Сидоров                                                                                         72000.00                                2019-07-01 1            NULL
3           Мария Кузнецова                                                                                      55000.00                                2021-11-20 1            2
5           Ольга Смирнова                                                                                       61000.00                                2020-09-05 2            NULL
6           Дмитрий Орлов                                                                                        58000.00                                2022-04-18 2            5
7           Елена Волкова                                                                                        52000.00                                2023-06-01 2            NULL
10          Алексей Лебедев                                                                                      90000.00                                2018-05-25 4            NULL

(затронуто строк: 7)

EmployeeId  EmployeeName                                                                                         Salary                                  HireDate   DepartmentId ManagerId
----------- ---------------------------------------------------------------------------------------------------- --------------------------------------- ---------- ------------ -----------
4           Иван Петров                                                                                          48000.00                                2023-02-10 1            1
7           Елена Волкова                                                                                        52000.00                                2023-06-01 2            NULL

(затронуто строк: 2)

EmployeeId  EmployeeName                                                                                         Salary                                  HireDate   DepartmentId ManagerId
----------- ---------------------------------------------------------------------------------------------------- --------------------------------------- ---------- ------------ -----------
1           Анна Иванова                                                                                         65000.00                                2020-03-15 1            NULL
10          Алексей Лебедев                                                                                      90000.00                                2018-05-25 4            NULL

(затронуто строк: 2)

EmployeeId  EmployeeName                                                                                         Salary                                  HireDate   DepartmentId ManagerId
----------- ---------------------------------------------------------------------------------------------------- --------------------------------------- ---------- ------------ -----------
5           Ольга Смирнова                                                                                       61000.00                                2020-09-05 2            NULL
6           Дмитрий Орлов                                                                                        58000.00                                2022-04-18 2            5
7           Елена Волкова                                                                                        52000.00                                2023-06-01 2            NULL

(затронуто строк: 3)

EmployeeId  EmployeeName                                                                                         Salary                                  HireDate   DepartmentId ManagerId
----------- ---------------------------------------------------------------------------------------------------- --------------------------------------- ---------- ------------ -----------
3           Мария Кузнецова                                                                                      55000.00                                2021-11-20 1            2
4           Иван Петров                                                                                          48000.00                                2023-02-10 1            1
6           Дмитрий Орлов                                                                                        58000.00                                2022-04-18 2            5
7           Елена Волкова                                                                                        52000.00                                2023-06-01 2            NULL
8           Сергей Морозов                                                                                       45000.00                                2021-12-12 3            NULL
9           Наталья Соколова                                                                                     43000.00                                2024-01-15 3            10

(затронуто строк: 6)

## Task 04 - ORDER BY + TOP: сортировка и лимит
### Запрос
SELECT TOP 3 * 
FROM Employees 
ORDER BY ISNULL(Salary, 0) DESC;

SELECT TOP 5 * 
FROM Employees 
ORDER BY ISNULL(HireDate, '9999-12-31') ASC;

SELECT * 
FROM Employees 
ORDER BY ISNULL(DepartmentId, 0) ASC, ISNULL(Salary, 0) DESC;

### Результат
EmployeeId  EmployeeName                                                                                         Salary                                  HireDate   DepartmentId ManagerId
----------- ---------------------------------------------------------------------------------------------------- --------------------------------------- ---------- ------------ -----------
10          Алексей Лебедев                                                                                      90000.00                                2018-05-25 4            NULL
2           Пётр Сидоров                                                                                         72000.00                                2019-07-01 1            NULL
1           Анна Иванова                                                                                         65000.00                                2020-03-15 1            NULL

(затронуто строк: 3)

EmployeeId  EmployeeName                                                                                         Salary                                  HireDate   DepartmentId ManagerId
----------- ---------------------------------------------------------------------------------------------------- --------------------------------------- ---------- ------------ -----------
10          Алексей Лебедев                                                                                      90000.00                                2018-05-25 4            NULL
2           Пётр Сидоров                                                                                         72000.00                                2019-07-01 1            NULL
1           Анна Иванова                                                                                         65000.00                                2020-03-15 1            NULL
5           Ольга Смирнова                                                                                       61000.00                                2020-09-05 2            NULL
3           Мария Кузнецова                                                                                      55000.00                                2021-11-20 1            2

(затронуто строк: 5)

EmployeeId  EmployeeName                                                                                         Salary                                  HireDate   DepartmentId ManagerId
----------- ---------------------------------------------------------------------------------------------------- --------------------------------------- ---------- ------------ -----------
2           Пётр Сидоров                                                                                         72000.00                                2019-07-01 1            NULL
1           Анна Иванова                                                                                         65000.00                                2020-03-15 1            NULL
3           Мария Кузнецова                                                                                      55000.00                                2021-11-20 1            2
4           Иван Петров                                                                                          48000.00                                2023-02-10 1            1
5           Ольга Смирнова                                                                                       61000.00                                2020-09-05 2            NULL
6           Дмитрий Орлов                                                                                        58000.00                                2022-04-18 2            5
7           Елена Волкова                                                                                        52000.00                                2023-06-01 2            NULL
8           Сергей Морозов                                                                                       45000.00                                2021-12-12 3            NULL
9           Наталья Соколова                                                                                     43000.00                                2024-01-15 3            10
10          Алексей Лебедев                                                                                      90000.00                                2018-05-25 4            NULL

## Task 05 - Агрегация: COUNT, SUM, AVG, MIN, MAX
### Запрос
SELECT 
    COUNT(*) AS TotalCount,
    ISNULL(SUM(Salary), 0) AS TotalSalary,
    ISNULL(CAST(ROUND(AVG(Salary), 2) AS DECIMAL(10,2)), 0) AS AverageSalary,
    ISNULL(MIN(Salary), 0) AS MinSalary,
    ISNULL(MAX(Salary), 0) AS MaxSalary,
    ISNULL(SUM(CASE WHEN Salary > 50000 THEN 1 ELSE 0 END), 0) AS HighSalaryCount
FROM Employees;
### Результат
TotalCount  TotalSalary                             AverageSalary                           MinSalary                               MaxSalary                               HighSalaryCount
----------- --------------------------------------- --------------------------------------- --------------------------------------- --------------------------------------- ---------------
10          589000.00                               58900.00                                43000.00                                90000.00                                7

## Task 06 - GROUP BY: статистика по отделам
### Запрос
SELECT 
    DepartmentId,
    COUNT(*) AS EmpCount,
    ISNULL(CAST(ROUND(AVG(Salary), 2) AS DECIMAL(10,2)), 0) AS AvgSal,
    ISNULL(SUM(Salary), 0) AS TotalSal
FROM Employees
GROUP BY DepartmentId
ORDER BY AvgSal DESC;
### Результат
DepartmentId EmpCount    AvgSal                                  TotalSal
------------ ----------- --------------------------------------- ---------------------------------------
4            1           90000.00                                90000.00
1            4           60000.00                                240000.00
2            3           57000.00                                171000.00
3            2           44000.00                                88000.00

## Task 07 - GROUP BY + HAVING: фильтрация групп
### Запрос
SELECT DepartmentId FROM Employees GROUP BY DepartmentId HAVING COUNT(*) > 2;
SELECT DepartmentId FROM Employees GROUP BY DepartmentId HAVING AVG(Salary) > 55000;
SELECT DepartmentId FROM Employees GROUP BY DepartmentId HAVING SUM(Salary) > 150000;
### Результат
DepartmentId
------------
1
2

(затронуто строк: 2)

DepartmentId
------------
1
2
4

(затронуто строк: 3)

DepartmentId
------------
1
2

(затронуто строк: 2)

## Task 08 - INNER JOIN: сотрудники и отделы
### Запрос
SELECT 
    e.EmployeeName, 
    d.DepartmentName, 
    e.Salary
FROM Employees e
INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
ORDER BY d.DepartmentName, e.Salary DESC;
### Результат
EmployeeName                                                                                         DepartmentName                                                                                       Salary
---------------------------------------------------------------------------------------------------- ---------------------------------------------------------------------------------------------------- ---------------------------------------
Ольга Смирнова                                                                                       Аналитика                                                                                            61000.00
Дмитрий Орлов                                                                                        Аналитика                                                                                            58000.00
Елена Волкова                                                                                        Аналитика                                                                                            52000.00
Алексей Лебедев                                                                                      Менеджмент                                                                                           90000.00
Пётр Сидоров                                                                                         Разработка                                                                                           72000.00
Анна Иванова                                                                                         Разработка                                                                                           65000.00
Мария Кузнецова                                                                                      Разработка                                                                                           55000.00
Иван Петров                                                                                          Разработка                                                                                           48000.00
Сергей Морозов                                                                                       Тестирование                                                                                         45000.00
Наталья Соколова                                                                                     Тестирование                                                                                         43000.00

## Task 09 - LEFT JOIN: сотрудники без проектов
### Запрос
SELECT 
    e.EmployeeId, 
    e.EmployeeName,
    ep.ProjectId -- Показываем для наглядности в отчете, что тут NULL
FROM Employees e
LEFT JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId
WHERE ep.EmployeeId IS NULL; -- Строго через IS NULL
### Результат
EmployeeId  EmployeeName                                                                                         ProjectId
----------- ---------------------------------------------------------------------------------------------------- -----------
9           Наталья Соколова                                                                                     NULL

## Task 10 - Множественный JOIN: сотрудники, отделы, проекты
### Запрос
SELECT 
    e.EmployeeName, 
    d.DepartmentName, 
    p.ProjectName, 
    ISNULL(ep.Hours, 0) AS Hours
FROM Employees e
INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
INNER JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId
INNER JOIN Projects p ON ep.ProjectId = p.ProjectId
ORDER BY d.DepartmentName, e.EmployeeName, p.ProjectName;
### Результат
EmployeeName                                                                                         DepartmentName                                                                                       ProjectName                                                                                          Hours
---------------------------------------------------------------------------------------------------- ---------------------------------------------------------------------------------------------------- ---------------------------------------------------------------------------------------------------- -----------
Дмитрий Орлов                                                                                        Аналитика                                                                                            AI Assistant                                                                                         50
Дмитрий Орлов                                                                                        Аналитика                                                                                            Data Warehouse                                                                                       70
Елена Волкова                                                                                        Аналитика                                                                                            Mobile App                                                                                           95
Ольга Смирнова                                                                                       Аналитика                                                                                            Data Warehouse                                                                                       110
Алексей Лебедев                                                                                      Менеджмент                                                                                           AI Assistant                                                                                         200
Алексей Лебедев                                                                                      Менеджмент                                                                                           CRM System                                                                                           30
Анна Иванова                                                                                         Разработка                                                                                           CRM System                                                                                           120
Анна Иванова                                                                                         Разработка                                                                                           Data Warehouse                                                                                       80
Иван Петров                                                                                          Разработка                                                                                           Legacy Refactor                                                                                      40
Иван Петров                                                                                          Разработка                                                                                           Mobile App                                                                                           90
Мария Кузнецова                                                                                      Разработка                                                                                           Mobile App                                                                                           100
Пётр Сидоров                                                                                         Разработка                                                                                           AI Assistant                                                                                         60
Пётр Сидоров                                                                                         Разработка                                                                                           CRM System                                                                                           150
Сергей Морозов                                                                                       Тестирование                                                                                         Legacy Refactor                                                                                      130

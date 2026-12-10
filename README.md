# Лабораторная работа №6: Многоуровневая архитектура приложения (C# WinForms)

Приложение «Новогодний подарок» (v1.1), реализованное с использованием 4-уровневой архитектуры:
- **BusinessObjects (Business Layer):** модели предметной области (`Sweet`, `GiftBox`) и строгий механизм валидации (`BusinessObject`, `BusinessRule`).
- **DataAccess (Data Access Layer):** паттерн DAO (`ISweetDao`, `XmlSweetDao`) для чтения, добавления, удаления позиций каталога и экспорта подарка в XML.
- **Services (Service Layer):** паттерн Façade (`IGiftService`, `GiftService`) для связи интерфейса с бизнес-логикой и данными.
- **Laba6_WinForms (Presentation Layer):** графический интерфейс пользователя на Windows Forms с управлением каталогом и сборкой подарка.

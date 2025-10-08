using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace UnitTestProject1
{
    [TestClass]
    public class AuthTestsByCases
    {
        private Dictionary<string, (string PasswordHash, string Role)> users;

        private static string Hash(string pwd)
        {
            using (var sha = SHA256.Create())
                return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(pwd)));
        }

        public string auth(string username, string password)
        {
            if (string.IsNullOrEmpty(username) && string.IsNullOrEmpty(password))
                return "Пожалуйста, введите логин и пароль.";

            if (string.IsNullOrEmpty(username))
                return "Пожалуйста, введите логин.";

            if (string.IsNullOrEmpty(password))
                return "Пожалуйста, введите пароль.";

            string hashedPassword = Hash(password);

            if (users.TryGetValue(username, out var userInfo))
            {
                if (userInfo.PasswordHash == hashedPassword)
                    return $"Успешный вход. Ваша роль: {userInfo.Role}.";
                else
                    return "Неверный логин или пароль.";
            }
            else
            {
                return "Неверный логин или пароль.";
            }
        }

        [TestInitialize]
        public void Init()
        {
            users = new Dictionary<string, (string PasswordHash, string Role)>
            {
                { "partner1", (Hash("123"), "Партнер") },
                { "manager1", (Hash("123"), "Менеджер") }
            };
        }

        [TestMethod]
        public void test1()
        {
            string result = auth("manager1", "123");
            Assert.AreEqual("Успешный вход. Ваша роль: Менеджер.", result);
        }

        [TestMethod]
        public void test2()
        {
            string result = auth("partner1", "123");
            Assert.AreEqual("Успешный вход. Ваша роль: Партнер.", result);
        }

        [TestMethod]
        public void test3()
        {
            string result = auth("", "");
            Assert.AreEqual("Пожалуйста, введите логин и пароль.", result);
        }

        [TestMethod]
        public void test4()
        {
            string result = auth("", "123");
            Assert.AreEqual("Пожалуйста, введите логин.", result);
        }
        [TestMethod]
        public void test5()
        {
            string result = auth("manager1", "");
            Assert.AreEqual("Пожалуйста, введите пароль.", result);
        }

        [TestMethod]
        public void test6()
        {
            string result = auth("anonim", "anonim");
            Assert.AreEqual("Неверный логин или пароль.", result);
        }
    }
}

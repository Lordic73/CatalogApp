using System;
using System.IO;

namespace Lab13
{
    public class LoginService
    {
        /// <summary>
        /// Проверяет логин и пароль по файлу users.txt.
        /// </summary>
        /// <returns>Возвращает имя пользователя, "нет файла" или null (если не найден).</returns>
        public string Authenticate(string login, string password)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Constants.UsersFileName);

            if (!File.Exists(filePath))
                return Constants.FileNotFoundMessage;

            foreach (string line in File.ReadAllLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                    continue;

                string[] parts = line.Split(';');
                if (parts.Length >= 3 && parts[0] == login && parts[1] == password)
                    return parts[2];
            }
            return null;
        }
    }
}
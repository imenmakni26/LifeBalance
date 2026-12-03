using System;
using System.Linq;
using System.Net.Mail;

namespace LifeBalance.Avalonia.Services
{
    public static class PasswordPolicy
    {
        public static bool IsValid(string? password, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrEmpty(password) || password.Length < 9)
            {
                errorMessage = "Le mot de passe doit contenir au moins 9 caractères.";
                return false;
            }

            if (!password.Any(char.IsLower))
            {
                errorMessage = "Le mot de passe doit contenir au moins une lettre minuscule.";
                return false;
            }

            if (!password.Any(char.IsUpper))
            {
                errorMessage = "Le mot de passe doit contenir au moins une lettre majuscule.";
                return false;
            }

            if (!password.Any(char.IsDigit))
            {
                errorMessage = "Le mot de passe doit contenir au moins un chiffre.";
                return false;
            }

            if (!password.Any(c => !char.IsLetterOrDigit(c)))
            {
                errorMessage = "Le mot de passe doit contenir au moins un caractère spécial (symbole).";
                return false;
            }

            return true;
        }

        public static bool IsValidEmail(string? email, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Veuillez saisir une adresse e-mail.";
                return false;
            }

            var trimmed = email.Trim();

            try
            {
                var addr = new MailAddress(trimmed);
                if (!string.Equals(addr.Address, trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    errorMessage = "Le format de l'adresse e-mail est invalide.";
                    return false;
                }

                var atIndex = trimmed.IndexOf('@');
                if (atIndex <= 0 || atIndex >= trimmed.Length - 1)
                {
                    errorMessage = "Le format de l'adresse e-mail est invalide.";
                    return false;
                }

                var domain = trimmed[(atIndex + 1)..];
                if (!domain.Contains('.') || domain.StartsWith('.') || domain.EndsWith('.'))
                {
                    errorMessage = "Veuillez saisir une adresse e-mail valide (ex. nom@domaine.com).";
                    return false;
                }

                return true;
            }
            catch
            {
                errorMessage = "Le format de l'adresse e-mail est invalide.";
                return false;
            }
        }
    }
}
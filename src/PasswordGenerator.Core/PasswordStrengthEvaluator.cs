namespace PasswordGenerator.Core;

/// <summary>Scores a password by length and character diversity.</summary>
public static class PasswordStrengthEvaluator
{
    public static int GetScore(string? password)
    {
        if (string.IsNullOrEmpty(password)) return 0;

        if (password.Length < 8)
        {
            return Math.Clamp((int)(password.Length * 2), 0, 24);
        }

        var poolSize = 0;
        if (password.Any(CharacterSets.Uppercase.Contains)) poolSize += 26;
        if (password.Any(CharacterSets.Lowercase.Contains)) poolSize += 26;
        if (password.Any(CharacterSets.Digits.Contains)) poolSize += 10;
        if (password.Any(CharacterSets.Special.Contains)) poolSize += CharacterSets.Special.Length;
        poolSize = Math.Max(1, poolSize);

        var entropyBits = password.Length * Math.Log2(poolSize);
        var totalPenalties = 0;
        var hasRepeatingRun = false;
        var hasAscendingRun = false;
        var hasDescendingRun = false;

        for (var i = 2; i < password.Length; i++)
        {
            if (password[i] == password[i - 1] && password[i - 1] == password[i - 2])
                hasRepeatingRun = true;
            if (password[i] == password[i - 1] + 1 && password[i - 1] == password[i - 2] + 1)
                hasAscendingRun = true;
            if (password[i] == password[i - 1] - 1 && password[i - 1] == password[i - 2] - 1)
                hasDescendingRun = true;
        }

        if (hasRepeatingRun) totalPenalties += 15;
        if (hasAscendingRun) totalPenalties += 15;
        if (hasDescendingRun) totalPenalties += 15;
        if (poolSize is 8 or 10 or 26) totalPenalties += 10;

        var effectiveEntropy = Math.Max(0, entropyBits - totalPenalties);
        int score;
        if (effectiveEntropy >= 80)
            score = 75 + Math.Min(25, (int)((effectiveEntropy - 80) / 4));
        else if (effectiveEntropy >= 60)
            score = Math.Min(74, 50 + (int)((effectiveEntropy - 60) / 0.8));
        else if (effectiveEntropy >= 40)
            score = Math.Min(49, 25 + (int)((effectiveEntropy - 40) / 0.8));
        else if (effectiveEntropy > 0)
            score = Math.Min(24, Math.Max(1, (int)(effectiveEntropy / 1.6)));
        else
            score = 0;

        return Math.Clamp(score, 0, 100);
    }

    public static int Score(string? password) => GetScore(password);

    public static PasswordStrength Evaluate(string? password) => GetScore(password) switch
    {
        < 25 => PasswordStrength.Weak,
        < 50 => PasswordStrength.Fair,
        < 75 => PasswordStrength.Strong,
        _ => PasswordStrength.VeryStrong
    };

    public static string GetDescription(PasswordStrength strength) => strength switch
    {
        PasswordStrength.Weak => "This password can be guessed quickly. Increase the length and use more character types.",
        PasswordStrength.Fair => "This password offers moderate protection. A longer password with more character types will improve it.",
        PasswordStrength.Strong => "This password is strong. It has good entropy and would take significant effort to brute-force.",
        _ => "This password is highly secure. Its entropy makes it resistant to brute-force attacks."
    };

    public static string Description(PasswordStrength strength) => GetDescription(strength);
}

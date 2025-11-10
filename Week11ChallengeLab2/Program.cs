// Given a string text, you want to use the characters
// of text to form as many instances of the word "balloon"
// as possible.You can use each character in text at
// most once. Return the maximum number of instances that can be formed.

string text = "loonbalxballpoon";
string text2 = "nlaebolko";
string text3 = "leetcode";
Console.WriteLine(MaxNumberOfBalloons(text));  // Output: 2
Console.WriteLine(MaxNumberOfBalloons(text2)); // Output: 1
Console.WriteLine(MaxNumberOfBalloons(text3)); // Output: 0

static int MaxNumberOfBalloons(string text)
{
    // Create a dictionary to count the frequency of each character in the text
    var charCount = new Dictionary<char, int>();
    foreach (var c in text)
    {
        if (charCount.ContainsKey(c))
            charCount[c]++;
        else
            charCount[c] = 1;
    }
    // The word "balloon" requires:
    // b: 1, a: 1, l: 2, o: 2, n: 1
    int countB = charCount.ContainsKey('b') ? charCount['b'] : 0;
    int countA = charCount.ContainsKey('a') ? charCount['a'] : 0;
    int countL = charCount.ContainsKey('l') ? charCount['l'] / 2 : 0; // 'l' is needed twice
    int countO = charCount.ContainsKey('o') ? charCount['o'] / 2 : 0; // 'o' is needed twice
    int countN = charCount.ContainsKey('n') ? charCount['n'] : 0;
    // The maximum number of "balloon" instances is determined by the limiting character
    return Math.Min(Math.Min(Math.Min(countB, countA), Math.Min(countL, countO)), countN);
}
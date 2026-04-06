using System;

Console.WriteLine("=== 🪄 魔法の計算機へようこそ ===");

Console.Write("好きな数字を入力してね: ");
string? input = Console.ReadLine();

// 入力された文字を「数字」に変換する（ここがデバッグの見どころ！）
if (int.TryParse(input, out int number))
{
    int magicFactor = 10; // 魔法の倍率
    int result = number * magicFactor;

    Console.WriteLine("計算中...");
    
    // ↓ ここに赤い丸（ブレークポイント）を置くのがおすすめ！
    Console.WriteLine($"{number} に魔法をかけると {result} になりました！");
}
else
{
    Console.WriteLine("⚠️ 数字を入れてほしかったな...");
}

Console.WriteLine("=== プログラム終了 ===");
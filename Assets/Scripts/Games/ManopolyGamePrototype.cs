using UnityEngine;
using System;

namespace HalaManopoly
{
    /// <summary>
    /// Local pass-and-play Manopoly prototype. Implements turns, dice, movement,
    /// purchasable properties, rent, cash, and a simple win condition.
    /// Online play, official Monopoly branding/rules, cards, and persistence are not included.
    /// </summary>
    public sealed class ManopolyGamePrototype : MonoBehaviour
    {
        private const int StartingCash = 1500;
        private static readonly string[] Tiles =
        {
            "البداية", "شارع النخيل", "صندوق الحظ", "شارع دجلة",
            "ضريبة", "محطة بغداد", "شارع الرافدين", "صندوق الحظ",
            "شارع آشور", "السجن", "شارع بابل", "محطة نينوى",
            "شارع سومر", "استراحة", "شارع أور", "شارع أكد"
        };
        private static readonly int[] Prices =
        {
            0, 120, 0, 140, 100, 200, 160, 0,
            180, 0, 200, 200, 220, 0, 240, 260
        };
        private static readonly int[] Rents =
        {
            0, 20, 0, 24, 0, 35, 28, 0,
            32, 0, 36, 35, 40, 0, 44, 48
        };
        private static readonly Color Charcoal = new Color(0.055f, 0.052f, 0.05f);
        private static readonly Color Bronze = new Color(0.45f, 0.25f, 0.13f);
        private static readonly Color Gold = new Color(0.82f, 0.68f, 0.42f);
        private static readonly Color Cream = new Color(0.94f, 0.91f, 0.84f);

        private sealed class Player
        {
            public string Name;
            public int Cash = StartingCash;
            public int Position;
            public bool Bankrupt;
            public Player(string name) { Name = name; }
        }

        private readonly Player[] players = { new Player("اللاعب الأول"), new Player("اللاعب الثاني") };
        private readonly int[] owners = new int[Tiles.Length];
        private int currentPlayer;
        private int lastRoll;
        private bool hasRolled;
        private bool gameOver;
        private string message = "ابدأ برمي النرد. اللعب محلي للاعبين على نفس الجهاز.";
        private GUISkin skin;
        private float scale = 1f;

        public static void Open()
        {
            var existing = FindObjectOfType<ManopolyGamePrototype>();
            if (existing != null) { existing.gameObject.SetActive(true); return; }
            var go = new GameObject("Manopoly Local Match");
            DontDestroyOnLoad(go);
            go.AddComponent<ManopolyGamePrototype>();
        }

        private void Awake()
        {
            for (int i = 0; i < owners.Length; i++) owners[i] = -1;
        }

        private void OnGUI()
        {
            scale = Mathf.Min(Screen.width / 430f, Screen.height / 760f);
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1));
            float w = Screen.width / scale;
            float h = Screen.height / scale;
            DrawBackground(w, h);
            if (skin == null) skin = GUI.skin;
            DrawHeader(w);
            DrawPlayers(w);
            DrawBoard(w, h);
            DrawControls(w, h);
            GUI.matrix = Matrix4x4.identity;
        }

        private void DrawBackground(float w, float h)
        {
            GUI.color = Charcoal;
            GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        private void DrawHeader(float w)
        {
            GUI.color = new Color(0.12f, 0.11f, 0.10f);
            GUI.DrawTexture(new Rect(12, 12, w - 24, 54), Texture2D.whiteTexture);
            GUI.color = Color.white;
            Label(new Rect(20, 18, w - 40, 42), "HALA MANOPOLY", 24, Gold, TextAnchor.MiddleCenter, true);
        }

        private void DrawPlayers(float w)
        {
            float y = 78;
            for (int i = 0; i < players.Length; i++)
            {
                var p = players[i];
                GUI.color = i == currentPlayer ? Bronze : new Color(0.14f, 0.13f, 0.12f);
                GUI.DrawTexture(new Rect(14 + i * ((w - 38) / 2 + 10), y, (w - 38) / 2, 70), Texture2D.whiteTexture);
                GUI.color = Color.white;
                Label(new Rect(20 + i * ((w - 38) / 2 + 10), y + 5, (w - 50) / 2, 28), p.Name, 15, Cream, TextAnchor.MiddleCenter, true);
                Label(new Rect(20 + i * ((w - 38) / 2 + 10), y + 34, (w - 50) / 2, 28), p.Cash.ToString("N0") + " ذهب", 16, Gold, TextAnchor.MiddleCenter, true);
            }
        }

        private void DrawBoard(float w, float h)
        {
            float boardY = 164;
            float boardH = Mathf.Min(h * 0.43f, 330);
            float tileW = (w - 42) / 5f;
            float tileH = boardH / 5f;
            Label(new Rect(15, boardY - 28, w - 30, 24), "لوحة اللعب", 17, Gold, TextAnchor.MiddleCenter, true);

            for (int i = 0; i < Tiles.Length; i++)
            {
                int row, col;
                if (i < 5) { row = 0; col = i; }
                else if (i < 8) { row = i - 4; col = 4; }
                else if (i < 13) { row = 4; col = 12 - i; }
                else { row = 16 - i; col = 0; }

                float x = 15 + col * tileW;
                float y = boardY + row * tileH;
                GUI.color = i == players[0].Position || i == players[1].Position
                    ? Bronze : new Color(0.17f, 0.16f, 0.14f);
                GUI.DrawTexture(new Rect(x + 1, y + 1, tileW - 2, tileH - 2), Texture2D.whiteTexture);
                GUI.color = Color.white;

                string owner = owners[i] < 0 ? "" : (owners[i] == 0 ? "م1" : "م2");
                string text = Tiles[i] + "\n" + (Prices[i] > 0 ? Prices[i] + " ذهب" : owner);
                Label(new Rect(x + 2, y + 3, tileW - 4, tileH - 6), text, 10, Cream, TextAnchor.MiddleCenter, false);
                if (players[0].Position == i) Label(new Rect(x + 2, y + tileH - 18, tileW / 2, 16), "●", 13, new Color(1f, .78f, .28f), TextAnchor.MiddleCenter, true);
                if (players[1].Position == i) Label(new Rect(x + tileW / 2, y + tileH - 18, tileW / 2, 16), "●", 13, new Color(.55f, .78f, 1f), TextAnchor.MiddleCenter, true);
            }

            GUI.color = new Color(0.09f, 0.085f, 0.08f);
            GUI.DrawTexture(new Rect(15 + tileW + 3, boardY + tileH + 3, tileW * 3 - 6, tileH * 3 - 6), Texture2D.whiteTexture);
            GUI.color = Color.white;
            Label(new Rect(15 + tileW + 8, boardY + tileH + 16, tileW * 3 - 16, tileH * 2 - 20),
                "الدور: " + players[currentPlayer].Name + "\n" + (hasRolled ? "نتيجة النرد: " + lastRoll : "ارمِ النرد"), 15, Gold, TextAnchor.MiddleCenter, true);
        }

        private void DrawControls(float w, float h)
        {
            float y = 164 + Mathf.Min(h * 0.43f, 330) + 12;
            Label(new Rect(18, y, w - 36, 52), message, 13, Cream, TextAnchor.MiddleCenter, false);
            y += 58;

            if (!hasRolled && !gameOver)
            {
                if (Button(new Rect(22, y, w - 44, 52), "رمي النرد")) Roll();
            }
            else if (hasRolled && !gameOver)
            {
                int pos = players[currentPlayer].Position;
                bool canBuy = Prices[pos] > 0 && owners[pos] == -1 && players[currentPlayer].Cash >= Prices[pos];
                if (canBuy)
                {
                    if (Button(new Rect(22, y, (w - 52) / 2, 52), "شراء العقار")) Buy();
                    if (Button(new Rect(30 + (w - 52) / 2, y, (w - 52) / 2, 52), "تجاوز الشراء")) EndTurn();
                }
                else if (Button(new Rect(22, y, w - 44, 52), "إنهاء الدور")) EndTurn();
            }
            else if (gameOver && Button(new Rect(22, y, w - 44, 52), "لعبة جديدة")) Restart();

            if (Button(new Rect(22, h - 62, w - 44, 42), "العودة إلى الواجهة"))
            {
                var lobby = FindObjectOfType<HalaLobbyBootstrap>();
                if (lobby != null) lobby.ShowLobby();
                Destroy(gameObject);
            }
        }

        private void Roll()
        {
            if (hasRolled || gameOver) return;
            lastRoll = UnityEngine.Random.Range(1, 7);
            Player p = players[currentPlayer];
            int old = p.Position;
            p.Position = (p.Position + lastRoll) % Tiles.Length;
            if (p.Position < old) { p.Cash += 200; message = "مررت بالبداية وحصلت على 200 ذهب. "; }
            else message = "";

            int owner = owners[p.Position];
            if (owner >= 0 && owner != currentPlayer)
            {
                int rent = Rents[p.Position];
                p.Cash -= rent;
                players[owner].Cash += rent;
                message += "دفعت إيجاراً قدره " + rent + " ذهب.";
            }
            else if (Prices[p.Position] == 0)
            {
                if (p.Position == 4) { p.Cash -= 100; message += "دفعت ضريبة 100 ذهب."; }
                else if (p.Position == 2 || p.Position == 7) { int bonus = UnityEngine.Random.Range(30, 151); p.Cash += bonus; message += "صندوق الحظ: ربحت " + bonus + " ذهب."; }
                else message += "وصلت إلى " + Tiles[p.Position] + ".";
            }
            else if (owner == currentPlayer) message += "هذا العقار ملكك.";
            else message += "يمكنك شراء " + Tiles[p.Position] + " مقابل " + Prices[p.Position] + " ذهب.";

            hasRolled = true;
            CheckWinner();
        }

        private void Buy()
        {
            Player p = players[currentPlayer];
            int pos = p.Position;
            if (!hasRolled || owners[pos] != -1 || Prices[pos] <= 0 || p.Cash < Prices[pos]) return;
            p.Cash -= Prices[pos];
            owners[pos] = currentPlayer;
            message = "اشتريت " + Tiles[pos] + ".";
            EndTurn();
        }

        private void EndTurn()
        {
            hasRolled = false;
            currentPlayer = 1 - currentPlayer;
            if (!gameOver) message = "دور " + players[currentPlayer].Name + ". ارمِ النرد.";
        }

        private void CheckWinner()
        {
            Player p = players[currentPlayer];
            if (p.Cash < 0)
            {
                p.Bankrupt = true;
                gameOver = true;
                message = players[1 - currentPlayer].Name + " فاز! انتهت أموال " + p.Name + ".";
            }
        }

        private void Restart()
        {
            for (int i = 0; i < owners.Length; i++) owners[i] = -1;
            for (int i = 0; i < players.Length; i++)
            {
                players[i].Cash = StartingCash;
                players[i].Position = 0;
                players[i].Bankrupt = false;
            }
            currentPlayer = 0;
            hasRolled = false;
            gameOver = false;
            lastRoll = 0;
            message = "لعبة جديدة بدأت. ارمِ النرد.";
        }

        private static void Label(Rect rect, string value, int size, Color color, TextAnchor anchor, bool bold)
        {
            var style = new GUIStyle(GUI.skin.label);
            style.fontSize = size;
            style.normal.textColor = color;
            style.alignment = anchor;
            style.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            style.wordWrap = true;
            GUI.Label(rect, value, style);
        }

        private static bool Button(Rect rect, string value)
        {
            var style = new GUIStyle(GUI.skin.button);
            style.fontSize = 16;
            style.fontStyle = FontStyle.Bold;
            style.normal.textColor = Cream;
            style.hover.textColor = Gold;
            style.normal.background = MakeTexture(new Color(0.42f, 0.23f, 0.12f));
            style.hover.background = MakeTexture(new Color(0.55f, 0.31f, 0.16f));
            return GUI.Button(rect, value, style);
        }

        private static Texture2D MakeTexture(Color color)
        {
            var tex = new Texture2D(1, 1);
            tex.SetPixel(0, 0, color);
            tex.Apply();
            return tex;
        }
    }
}
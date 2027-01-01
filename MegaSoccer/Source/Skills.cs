using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Swof.Engine;
using Skill = Swof.Engine.MatchEngine.TeamSkill;

sealed partial class Neon
{
    private sealed partial class Session
    {
        static Rectangle SkillBox(Skill skill) => new(851 + 204 * (int)skill, 682, 193, 37);

        void SkillInput(KeyboardState blue, KeyboardState red, KeyboardState prior, Point? click)
        {
            bool guest = engine.RedSkill;
            var keys = guest ? red : blue;
            var previous = guest ? prior : last;
            if (keys.IsKeyDown(Keys.M) || keys.IsKeyDown(Keys.X) || keys.IsKeyDown(Keys.Space) ||
                keys.IsKeyDown(Keys.F) || (guest ? redArmed : armed) != 0) return;
            bool Pick(Skill skill, Keys key) =>
                (keys.IsKeyDown(key) && !previous.IsKeyDown(key)) ||
                (click is Point point && SkillBox(skill).Contains(point));
            if (Pick(Skill.OneTwo, Keys.D1)) engine.RequestSkill(Skill.OneTwo, guest);
            else if (Pick(Skill.Switch, Keys.D2)) engine.RequestSkill(Skill.Switch, guest);
        }

        void DrawSkills(Neon host, int? first, int? second)
        {
            bool guest = engine.RedSkill;
            bool pad = guest ? secondConnected : PadConnected;
            host.Center(pad ? "movesPad" : "movesKeys", new Vector2(436,701));
            void DrawBox(Skill skill)
            {
                bool running = skill == Skill.OneTwo && engine.Returning;
                bool ready = (skill == Skill.OneTwo ? first : second) != null;
                string style = running ? "run" : ready ? guest ? "red" : "blue" : "off";
                string name = $"skill{(int)skill}{(pad ? 1 : 0)}{style}";
                host.Center(name, SkillBox(skill).Center.ToVector2());
            }
            DrawBox(Skill.OneTwo);
            DrawBox(Skill.Switch);
        }
    }
}

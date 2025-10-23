using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MineSweeperClasses
{
    public record GameStat(int Id, string Name, int Score, TimeSpan Time);
}

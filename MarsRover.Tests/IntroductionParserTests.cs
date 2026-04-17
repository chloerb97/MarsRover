using MarsRover.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarsRover.Tests
{
    public class InstructionParserTests
    {
        [Test]
        public void Parses_valid_instruction_string()
        {
            var parser = new InstructionParser();

            var result = parser.Parse("LMR");

            Assert.That(result, Is.EqualTo(new List<Instruction>
            {
                Instruction.L,
                Instruction.M,
                Instruction.R
            }));
        }

        [Test]
        public void Throws_error_on_invalid_instruction()
        {
            var parser = new InstructionParser();

            Assert.Throws<ArgumentException>(() => parser.Parse("LMX"));
        }
    }
}
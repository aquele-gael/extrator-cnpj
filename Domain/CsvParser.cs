using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public static class CsvParser
    {
        public struct Node
        {
            public readonly int Index, Length;
            public Node(int Index, int Length)
            {
                this.Index = Index;
                this.Length = Length;
            }
        }

        public static ReadOnlySpan<char> GetField(ReadOnlySpan<char> source, Node node)
        {
            return source.Slice(node.Index, node.Length);
        }

        public static List<Node> BreakLine(ReadOnlySpan<char> source)
        {
            var nodes = new List<Node>();

            int pos = 0, lastPos = 0;
            while (true)
            {
                GetNextField(source, pos, out pos);
                if (pos == lastPos)
                    break;

                if (pos - lastPos == 1)
                {
                    if (pos == source.Length - 1)
                    {
                        pos += 1;
                    }

                    nodes.Add(new Node(pos, 0));
                }
                else
                {
                    int endOffset;
                    if (pos == source.Length - 1)
                    {
                        endOffset = 1;
                    }
                    else
                    {
                        endOffset = 3;
                    }

                    nodes.Add(new Node(lastPos + 1, pos - lastPos - endOffset));
                }

                lastPos = pos;
            }

            return nodes;
        }

        private static void PushNumber(ReadOnlySpan<char> source, Node node, StringBuilder builder)
        {
            var content = source.Slice(node.Index, node.Length);
            if (content.Contains(','))
            {
                // TODO?
                builder.Append(content.ToString().Replace(',', '.'));
            }
            else
            {
                builder.Append(content);
            }
        }

        private static void PushString(ReadOnlySpan<char> source, Node node, StringBuilder builder)
        {
            var content = source.Slice(node.Index, node.Length);
            if (content.Contains('\''))
            {
                builder.Append(content.ToString().Replace('\'', '"'));
            }
            else
            {
                builder.Append(content);
            }
        }

        public static void PushColumnValue(ReadOnlySpan<char> source, Node node, int index, StringBuilder builder, EntitySchema schema)
        {
            switch (schema.Types[index])
            {
                case EntitySchema.PropertyType.String:
                    builder.Append('\'');
                    PushString(source, node, builder);
                    builder.Append('\'');
                    break;
                case EntitySchema.PropertyType.Number:
                    PushNumber(source, node, builder);
                    break;
                case EntitySchema.PropertyType.Date:
                    var date = ParseDateTimeFast(source, node);
                    if (date == DateTime.MinValue)
                    {
                        builder.Append("NULL");
                    }
                    else
                    {
                        builder.Append('\'');
                        builder.Append(date.Year);
                        builder.Append('-');
                        builder.Append(date.Month);
                        builder.Append('-');
                        builder.Append(date.Day);
                        builder.Append('\'');
                    }
                    break;
                default:
                    builder.Append(source.Slice(node.Index, node.Length));
                    break;
            }
        }

        private static DateTime ParseDateTimeFast(ReadOnlySpan<char> source, Node node)
        {
            if (node.Length != 8) return DateTime.MinValue;

            var start = node.Index;
            var year = (source[start + 0] - '0') * 1000 + (source[start + 1] - '0') * 100 + (source[start + 2] - '0') * 10 + source[start + 3] - '0';
            var month = (source[start + 4] - '0') * 10 + source[start + 5] - '0';
            var day = (source[start + 6] - '0') * 10 + source[start + 7] - '0';

            if (year == 0 || year < 1900 || month == 0 || month > 12 || day == 0 || day > 31) return DateTime.MinValue;
            return new DateTime(year, month, day);
        }

        private static void GetNextField(ReadOnlySpan<char> target, int pos, out int endpos)
        {
            if (pos >= target.Length || (pos == target.Length - 1 && target[pos] == '\"'))
            {
                endpos = pos;
                return;
            }

            // First character should be a quote "
            pos += 1;

            int quoteCount = 1;
            while (true)
            {
                if (pos >= target.Length) break;
                if (target[pos] == '\"')
                {
                    quoteCount += 1;
                    if (pos == target.Length - 1)
                    {
                        // End of input
                        break;
                    }
                    else if (target[pos + 1] == ';')
                    {
                        if (quoteCount % 2 == 0)
                        {
                            // End of input
                            pos += 2;
                            break;
                        }
                    }
                }
                pos += 1;
            }

            endpos = pos;
        }
    }
}

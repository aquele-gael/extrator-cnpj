using Domain.Annotations;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class EntitySchema
    {
        public string Name { get; set; } = "";
        public List<PropertyType> Types { get; set; } = new List<PropertyType>();
        public List<string> Properties { get; set; } = new List<string>();
        public List<(string, int)> PrimaryKeys { get; set; } = new();

        public enum PropertyType
        {
            String,
            Date,
            Integer,
            Number
        }

        public static EntitySchema Build<T>()
        {
            return new EntitySchema(typeof(T));
        }

        public static EntitySchema BuildSchema(string entity)
        {
            return entity.ToLower() switch
            {
                "cnae" => Build<Cnae>(),
                "empresa" => Build<Empresa>(),
                "estabelecimento" => Build<Estabelecimento>(),
                "motivosituacaocadastral" => Build<MotivoSituacaoCadastral>(),
                "municipio" => Build<Municipio>(),
                "naturezajuridica" => Build<NaturezaJuridica>(),
                "qualificacaodesocio" => Build<QualificacaoDeSocio>(),
                "simplesmei" => Build<SimplesMei>(),
                "socio" => Build<Socio>(),
                _ => throw new ArgumentException("Invalid entity")
            };
        }

        public EntitySchema(Type t)
        {
            Name = t.Name;

            var notIgnored = (PropertyInfo i) => i != null && i.GetCustomAttributes(typeof(ParsingIgnoredAttribute), false).Length == 0;

            int idx = 0;
            foreach (var prop in t.GetProperties().Where(notIgnored))
            {
                if (prop.GetCustomAttributes(typeof(PrimaryKeyAttribute), false).Length > 0)
                {
                    PrimaryKeys.Add((prop.Name, idx));
                }

                Types.Add(GetType(prop.PropertyType));
                Properties.Add(prop.Name);

                idx += 1;
            }

            if (PrimaryKeys.Count == 0 && Properties.Contains("Codigo"))
            {
                PrimaryKeys.Add(("Codigo", Properties.IndexOf("Codigo")));
            }
        }

        private static Type GetRealType(Type original)
        {
            Type? sub;
            if ((sub = Nullable.GetUnderlyingType(original)) != null)
            {
                original = sub;
            }

            return original;
        }

        private static PropertyType GetType(Type t)
        {
            t = GetRealType(t);

            if (t == typeof(string))
            {
                return PropertyType.String;
            }
            else if (t == typeof(int))
            {
                return PropertyType.Integer;
            }
            else if (t == typeof(double))
            {
                return PropertyType.Number;
            }
            else if (t == typeof(DateTime))
            {
                return PropertyType.Date;
            }
            else
            {
                throw new Exception("Unrecognized type");
            }
        }
    }
}

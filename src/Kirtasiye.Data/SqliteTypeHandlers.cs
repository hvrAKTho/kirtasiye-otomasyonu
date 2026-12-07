using System.Data;
using System.Globalization;
using Dapper;
using Kirtasiye.Core.Enums;

namespace Kirtasiye.Data;

public static class SqliteTypeHandlers
{
    private static int _registered;

    public static void Register()
    {
        if (Interlocked.Exchange(ref _registered, 1) == 1)
        {
            return;
        }

        SqlMapper.AddTypeHandler(new DecimalTypeHandler());
        SqlMapper.AddTypeHandler(new DateTimeTypeHandler());
        SqlMapper.AddTypeHandler(new BoolTypeHandler());
        SqlMapper.AddTypeHandler(new StringEnumTypeHandler<PaymentType>());
        SqlMapper.AddTypeHandler(new StringEnumTypeHandler<StockMovementType>());
        SqlMapper.AddTypeHandler(new StringEnumTypeHandler<CashTransactionType>());
        SqlMapper.AddTypeHandler(new StringEnumTypeHandler<UserRole>());
    }

    private sealed class DecimalTypeHandler : SqlMapper.TypeHandler<decimal>
    {
        public override void SetValue(IDbDataParameter parameter, decimal value)
        {
            parameter.Value = value;
        }

        public override decimal Parse(object value)
        {
            return value switch
            {
                decimal dec => dec,
                double dbl => Convert.ToDecimal(dbl, CultureInfo.InvariantCulture),
                float flt => Convert.ToDecimal(flt, CultureInfo.InvariantCulture),
                long lng => lng,
                int i => i,
                string s => decimal.Parse(s, NumberStyles.Any, CultureInfo.InvariantCulture),
                _ => Convert.ToDecimal(value, CultureInfo.InvariantCulture)
            };
        }
    }

    private sealed class DateTimeTypeHandler : SqlMapper.TypeHandler<DateTime>
    {
        public override void SetValue(IDbDataParameter parameter, DateTime value)
        {
            parameter.DbType = DbType.String;
            parameter.Value = value.Ticks % TimeSpan.TicksPerSecond == 0
                ? value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                : value.ToString("yyyy-MM-dd HH:mm:ss.fffffff", CultureInfo.InvariantCulture);
        }

        public override DateTime Parse(object value)
        {
            return value switch
            {
                DateTime dt => dt,
                string s => DateTime.Parse(s, CultureInfo.InvariantCulture, DateTimeStyles.None),
                _ => Convert.ToDateTime(value, CultureInfo.InvariantCulture)
            };
        }
    }

    private sealed class BoolTypeHandler : SqlMapper.TypeHandler<bool>
    {
        public override void SetValue(IDbDataParameter parameter, bool value)
        {
            parameter.DbType = DbType.Int64;
            parameter.Value = value ? 1L : 0L;
        }

        public override bool Parse(object value)
        {
            return value switch
            {
                bool b => b,
                long l => l != 0,
                int i => i != 0,
                short s => s != 0,
                byte bt => bt != 0,
                string str when str == "1" => true,
                string str when str == "0" => false,
                string str => bool.Parse(str),
                _ => Convert.ToInt64(value, CultureInfo.InvariantCulture) != 0
            };
        }
    }

    private sealed class StringEnumTypeHandler<TEnum> : SqlMapper.TypeHandler<TEnum>
        where TEnum : struct, Enum
    {
        public override void SetValue(IDbDataParameter parameter, TEnum value)
        {
            parameter.DbType = DbType.String;
            parameter.Value = value.ToString();
        }

        public override TEnum Parse(object value)
        {
            return value switch
            {
                TEnum e => e,
                string s => Enum.Parse<TEnum>(s, ignoreCase: true),
                long l => (TEnum)Enum.ToObject(typeof(TEnum), l),
                int i => (TEnum)Enum.ToObject(typeof(TEnum), i),
                _ => Enum.Parse<TEnum>(Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty, ignoreCase: true)
            };
        }
    }
}

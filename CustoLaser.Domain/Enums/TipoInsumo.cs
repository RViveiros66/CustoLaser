using System.ComponentModel;

namespace CustoLaser.Domain.Enums;

public enum TipoInsumo
{
    [Description("Material de fabricação")]
    Material = 1,

    [Description("Acabamento")]
    Acabamento = 2,

    [Description("Operacional")]
    Operacional = 3,

    [Description("Serviço terceirizado")]
    Servico = 4,

    [Description("Energia elétrica")]
    Energia = 5,

    [Description("Desgaste/manutenção de máquina")]
    Maquina = 6
}


using ElearningMvc.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElearningMvc.Data.Configurations;

internal static class Lengths
{
    public const int Name = 100;
    public const int Title = 200;
    public const int Url = 500;
    public const int Text = 1000;
    public const int LongText = 2000;
}

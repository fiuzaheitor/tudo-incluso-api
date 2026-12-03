using TudoInclusoApi.Common;
using TudoInclusoApi.Models.Enums;
using TudoInclusoApi.Services;

namespace TudoInclusoApi.Tests;

public class PricingTests
{
    [Fact]
    public void Locacao_multiplica_pelos_dias()
    {
        Assert.Equal(267m, PriceCalculator.LineTotal(ItemType.Rental, 89m, 1, 3));
        Assert.Equal(534m, PriceCalculator.LineTotal(ItemType.Rental, 89m, 2, 3));
    }

    [Theory]
    [InlineData(ItemType.Product)]
    [InlineData(ItemType.Service)]
    public void Produto_e_servico_ignoram_os_dias(ItemType type)
    {
        Assert.Equal(378m, PriceCalculator.LineTotal(type, 189m, 2, 5));
    }

    [Fact]
    public void Frete_economico_e_gratis_a_partir_de_499()
    {
        Assert.Equal(0m, PriceCalculator.ShippingOptions("01310100", 499m)[0].Price);
        Assert.True(PriceCalculator.ShippingOptions("01310100", 498.99m)[0].Price > 0);
    }

    [Fact]
    public void Expresso_e_mais_caro_e_mais_rapido()
    {
        var options = PriceCalculator.ShippingOptions("77001000", 100m);
        var standard = options.Single(o => o.Method == ShippingMethod.Standard);
        var express = options.Single(o => o.Method == ShippingMethod.Express);
        Assert.True(express.Price > standard.Price);
        Assert.True(express.Days < standard.Days);
    }

    [Fact]
    public void Regioes_mais_distantes_pagam_mais()
    {
        Assert.True(PriceCalculator.ShippingOptions("69000000", 100m)[0].Price > PriceCalculator.ShippingOptions("01310100", 100m)[0].Price);
    }

    [Fact]
    public void Carrinho_so_com_servicos_nao_tem_frete()
    {
        Assert.False(PriceCalculator.NeedsShipping([ItemType.Service, ItemType.Service]));
        Assert.True(PriceCalculator.NeedsShipping([ItemType.Service, ItemType.Rental]));
    }

    [Theory]
    [InlineData("Memória DDR5 32 GB (2x16)", "memoria-ddr5-32-gb-2x16")]
    [InlineData("  Assistência técnica  ", "assistencia-tecnica")]
    public void Slug_remove_acentos_e_simbolos(string name, string expected)
    {
        Assert.Equal(expected, SlugGenerator.Create(name));
    }
}

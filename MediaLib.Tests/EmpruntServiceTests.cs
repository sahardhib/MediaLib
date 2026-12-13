using MediaLib.Common;
using MediaLib.LoanService.Data;
using MediaLib.LoanService.Services;
using MediaLib.Shared;
using Microsoft.EntityFrameworkCore;
using Xunit;

public class EmpruntServiceTests
{
    private class FakeCatalog : ICatalogClient
    {
        public int Liberes;
        public Task<LivreDto> ReserverAsync(int id) => Task.FromResult(new LivreDto { Id = id, Titre = "Livre " + id });
        public Task LibererAsync(int id) { Liberes++; return Task.CompletedTask; }
    }

    private static (EmpruntService svc, FakeCatalog cat) Creer()
    {
        var opts = new DbContextOptionsBuilder<LoanDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        var cat = new FakeCatalog();
        return (new EmpruntService(new LoanDbContext(opts), cat), cat);
    }

    [Fact]
    public async Task Emprunt_dure_21_jours()
    {
        var (svc, _) = Creer();
        var e = await svc.EmprunterAsync("u1", "u1@x.com", 1);
        Assert.Equal(21, (e.DateRetourPrevue - e.DateEmprunt).Days);
    }

    [Fact]
    public async Task Sixieme_emprunt_est_refuse()
    {
        var (svc, _) = Creer();
        for (int i = 1; i <= 5; i++) await svc.EmprunterAsync("u1", "u1@x.com", i);
        await Assert.ThrowsAsync<ConflictException>(() => svc.EmprunterAsync("u1", "u1@x.com", 6));
    }

    [Fact]
    public async Task Retour_libere_un_exemplaire()
    {
        var (svc, cat) = Creer();
        var e = await svc.EmprunterAsync("u1", "u1@x.com", 1);
        await svc.RetourAsync(e.Id);
        Assert.Equal(1, cat.Liberes);
        await Assert.ThrowsAsync<ConflictException>(() => svc.RetourAsync(e.Id));
    }
}
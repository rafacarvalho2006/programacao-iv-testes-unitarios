using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using umfgcloud.loja.dominio.service.DTO;

namespace umfgcloud.aplicacao.service.testes.Classes
{
    [TestClass]
    public sealed class ProdutoServicoTestes : AbstractServicoTestes
    {
        private const string C_OWNER = "Juliano Maciel";
        private const string C_CATEGORY = "produto";

        private static ProdutoDTO.ProdutoRequest GetProdutoRequestValido()
            => new()
            {
                Descricao = "NOTEBOOK GAMER",
                EAN = "7891234567890",
                ValorCompra = 2500.00m,
                ValorVenda = 3999.99m,
            };

      

        [TestMethod]
        [Owner(C_OWNER)]
        [TestCategory(C_CATEGORY)]
        public void ProdutoServico_Instanciar_Falha()
        {
            try
            {
                
                using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

               
                Assert.ThrowsException<InvalidDataException>(() => GetProdutoServicoInvalidJWT(context));
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

    

        [TestMethod]
        [Owner(C_OWNER)]
        [TestCategory(C_CATEGORY)]
        public async Task ProdutoServico_AdicionarAsync_Sucesso()
        {
            try
            {
              
                using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());
                var servico = GetProdutoServicoValidJWT(context);
                var dto = GetProdutoRequestValido();

               
                await servico.AdicionarAsync(dto);
                var produto = (await servico.ObterTodosAsync()).FirstOrDefault();

            
                Assert.IsNotNull(produto);
                Assert.AreNotEqual(Guid.Empty, produto.Id);
                Assert.AreEqual("NOTEBOOK GAMER", produto.Descricao);
                Assert.AreEqual("7891234567890", produto.EAN);
                Assert.AreEqual(2500.00m, produto.ValorCompra);
                Assert.AreEqual(3999.99m, produto.ValorVenda);
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        [Owner(C_OWNER)]
        [TestCategory(C_CATEGORY)]
        public async Task ProdutoServico_AdicionarAsync_FalhaValorCompraNegativo()
        {
            try
            {
            
                using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());
                var servico = GetProdutoServicoValidJWT(context);
                var dto = new ProdutoDTO.ProdutoRequest()
                {
                    Descricao = "PRODUTO",
                    EAN = "7891234567890",
                    ValorCompra = -39.90m,
                    ValorVenda = 89.90m,
                };

              
                await Assert.ThrowsExceptionAsync<InvalidDataException>(() => servico.AdicionarAsync(dto));

            }

            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }
        //teste a quesito de curiosidade com valor negativo
        [TestMethod]
        [Owner(C_OWNER)]
        [TestCategory(C_CATEGORY)]
        public async Task ProdutoServico_AdicionarAsync_FalhaValorVendaNegativo()
        {
            try
            {
                // Arrange
                using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());
                var servico = GetProdutoServicoValidJWT(context);
                var dto = new ProdutoDTO.ProdutoRequest()
                {
                    Descricao = "PRODUTO",
                    EAN = "7891234567890",
                    ValorCompra = 39.90m,
                    ValorVenda = -89.90m,
                };

                // Act / Assert
                await Assert.ThrowsExceptionAsync<InvalidDataException>(() => servico.AdicionarAsync(dto));
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }


        [TestMethod]
        [Owner(C_OWNER)]
        [TestCategory(C_CATEGORY)]
        public async Task ProdutoServico_ObterTodosAsync_Sucesso()
        {
            try
            {
               
                using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());
                var servico = GetProdutoServicoValidJWT(context);
                await servico.AdicionarAsync(GetProdutoRequestValido());
                await servico.AdicionarAsync(GetProdutoRequestValido());

               
                var produtos = await servico.ObterTodosAsync();

              
                Assert.IsNotNull(produtos);
                Assert.AreEqual(2, produtos.Count());
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

     

        [TestMethod]
        [Owner(C_OWNER)]
        [TestCategory(C_CATEGORY)]
        public async Task ProdutoServico_ObterPorIdAsync_Sucesso()
        {
            try
            {
              
                using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());
                var servico = GetProdutoServicoValidJWT(context);
                await servico.AdicionarAsync(GetProdutoRequestValido());
                var produtoCadastrado = (await servico.ObterTodosAsync()).First();

               
                var produto = await servico.ObterPorIdAsync(produtoCadastrado.Id);

               
                Assert.IsNotNull(produto);
                Assert.AreEqual(produtoCadastrado.Id, produto.Id);
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        [Owner(C_OWNER)]
        [TestCategory(C_CATEGORY)]
        public async Task ProdutoServico_ObterPorIdAsync_Falha_NaoEncontrado()
        {
            try
            {
                
                using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());
                var servico = GetProdutoServicoValidJWT(context);
                var idInexistente = Guid.NewGuid();

               
                await Assert.ThrowsExceptionAsync<ApplicationException>(() => servico.ObterPorIdAsync(idInexistente));
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

       

        [TestMethod]
        [Owner(C_OWNER)]
        [TestCategory(C_CATEGORY)]
        public async Task ProdutoServico_RemoverAsync_Sucesso()
        {
            try
            {
            
                using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());
                var servico = GetProdutoServicoValidJWT(context);
                await servico.AdicionarAsync(GetProdutoRequestValido());
                var produtoCadastrado = (await servico.ObterTodosAsync()).First();

                
                await servico.RemoverAsync(produtoCadastrado.Id);

                
                Assert.AreEqual(0, (await servico.ObterTodosAsync()).Count());
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }
      //teste a quesito de curiosidade, teste com ID inexistente
        [TestMethod]
        [Owner(C_OWNER)]
        [TestCategory(C_CATEGORY)]
        public async Task ProdutoServico_RemoverAsync_Falha_NaoEncontrado()
        {
            try
            {
                // Arrange
                using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());
                var servico = GetProdutoServicoValidJWT(context);
                var idInexistente = Guid.NewGuid();

                // Act / Assert
                await Assert.ThrowsExceptionAsync<ApplicationException>(() => servico.RemoverAsync(idInexistente));
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }


        [TestMethod]
        [Owner(C_OWNER)]
        [TestCategory(C_CATEGORY)]
        public async Task ProdutoServico_AtualizarAsync_Sucesso()
        {
            try
            {
              
                using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());
                var servico = GetProdutoServicoValidJWT(context);
                await servico.AdicionarAsync(GetProdutoRequestValido());
                var produtoCadastrado = (await servico.ObterTodosAsync()).First();

                var dtoAtualizacao = new ProdutoDTO.ProdutoRequestWithId()
                {
                    Id = produtoCadastrado.Id,
                    Descricao = "NOTEBOOK ATUALIZADO",
                    EAN = "9999999999999",
                    ValorCompra = 3000.00m,
                    ValorVenda = 4999.99m,
                };

              
                await servico.AtualizarAsync(dtoAtualizacao);
                var produtoAtualizado = await servico.ObterPorIdAsync(produtoCadastrado.Id);

              
                Assert.IsNotNull(produtoAtualizado);
                Assert.AreEqual("NOTEBOOK ATUALIZADO", produtoAtualizado.Descricao);
                Assert.AreEqual(3000.00m, produtoAtualizado.ValorCompra);
                Assert.AreEqual(4999.99m, produtoAtualizado.ValorVenda);
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        [Owner(C_OWNER)]
        [TestCategory(C_CATEGORY)]
        public async Task ProdutoServico_AtualizarAsync_Falha_NaoEncontrado()
        {
            try
            {
             
                using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());
                var servico = GetProdutoServicoValidJWT(context);

                var dtoAtualizacao = new ProdutoDTO.ProdutoRequestWithId()
                {
                    Id = Guid.NewGuid(),
                    Descricao = "PRODUTO",
                    EAN = "1234567890000",
                    ValorCompra = 100.00m,
                    ValorVenda = 200.00m,
                };

              
                await Assert.ThrowsExceptionAsync<ApplicationException>(() => servico.AtualizarAsync(dtoAtualizacao));

            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }
    }
}
using COMMAN_UTILITY.Logger;
using DAL.Models;
using DAL.Repo;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace DAL.UOW
{

    public class Unitofwork
    {

        #region Private member variables...

        private readonly BankingContext _context;
        private readonly IMessageLogger _messageLogger;


        private Bankrepo bankrepo;
        private UserRepo userrepo;



        #endregion

        #region Constructor

        public Unitofwork(IConfiguration configuration, IMessageLogger logger)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            _context = new BankingContext();
            _messageLogger = logger;
        }

        #endregion


        public Bankrepo Bankrepo 
        {
            get
            {
                try
                {
                    if (bankrepo == null)
                    {
                        bankrepo = new Bankrepo(_context, _messageLogger);
                    }
                    return bankrepo;
                }
                catch (Exception ex)
                {
                    _messageLogger.Log(ex);
                    return null;
                }
            }

        }


        public UserRepo UserRepo 
        {
            get
            {
                try
                {
                    if (userrepo == null)
                    {
                        userrepo = new UserRepo(_context, _messageLogger);
                    }
                    return userrepo;
                }
                catch (Exception ex)
                {
                    _messageLogger.Log(ex);
                    return null;
                }
            }

        }


        #region Public member methods...

        public Task<int> SaveAsync()
        {
            return _context.SaveChangesAsync();
        }

        public int Save()
        {
            return _context.SaveChanges();
        }

        #endregion

        #region Implementing IDisposable...

        private bool _disposed = false;


        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    Debug.WriteLine("UnitOfWork is being disposed");
                    _context.Dispose();
                }
                _disposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }



        #endregion
    }
}

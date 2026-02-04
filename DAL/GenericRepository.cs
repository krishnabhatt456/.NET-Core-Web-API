
using COMMAN_UTILITY.Logger;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL
{
      public class GenericRepository<T> where T : class
    {
        #region Private member variables...

        internal BankingContext Context;      //actual context name
        internal DbSet<T> DbSet;
        private IMessageLogger _logger;

        #endregion
        #region Public Constructor...

        /// <summary>
        /// Public Constructor,initializes privately declared local variables.
        /// </summary>
        /// <param name="context"></param>
        public GenericRepository(BankingContext context, IMessageLogger logger) //Actual context name
        {
            this.Context = context;
            this.DbSet = context.Set<T>();
            _logger = logger;
        }

        #endregion


        #region Public member methods...

        ///// <summary>
        ///// generic Get method for Entities
        ///// </summary>
        ///// <returns></returns>
        //public virtual IEnumerable<T> Get()
        //{
        //    IQueryable<T> query = DbSet;
        //    return query.ToList();
        //}

        /// <summary>
        /// Generic get method on the basis of id for Entities.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual T GetByID(object id)
        {
            try
            {
                return DbSet.Find(id);
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }
        }

        /// <summary>
        /// generic Insert method for the entities
        /// </summary>
        /// <param name="entity"></param>
        public virtual void Insert(T entity)
        {
            try
            {
                DbSet.Add(entity);
            }
            catch (Exception ex)
            {
                _logger.Log(ex);

            }
        }

        /// <summary>
        /// Generic Delete method for the entities
        /// </summary>
        /// <param name="id"></param>
        //public virtual void Delete(object id)
        //{
        //    T entityToDelete = DbSet.Find(id);
        //    Delete(entityToDelete);
        //}

        /// <summary>
        /// Generic Delete method for the entities
        /// </summary>
        /// <param name="entityToDelete"></param>
        //public virtual void Delete(T entityToDelete)
        //{
        //    if (Context.Entry(entityToDelete).State == EntityState.Detached)
        //    {
        //        DbSet.Attach(entityToDelete);
        //    }
        //    DbSet.Remove(entityToDelete);
        //}

        ///// <summary>
        ///// Generic update method for the entities
        ///// </summary>
        ///// <param name="entityToUpdate"></param>
        //public virtual void Update(T entityToUpdate)
        //{
        //    DbSet.Attach(entityToUpdate);
        //    Context.Entry(entityToUpdate).State = EntityState.Modified;
        //}

        /// <summary>
        /// generic method to get many record on the basis of a condition.
        /// </summary>
        /// <param name="where"></param>
        /// <returns></returns>
        public virtual IEnumerable<T> GetMany(Func<T, bool> where)
        {
            try
            {
                return DbSet.Where(where).ToList();
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }
        }

        /// <summary>
        /// generic method to get many record on the basis of a condition but query able.
        /// </summary>
        /// <param name="where"></param>
        /// <returns></returns>
        public virtual IQueryable<T> GetManyQueryable(Func<T, bool> where)
        {
            try
            {
                return DbSet.Where(where).AsQueryable();
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }
        }



        /// <summary>
        /// generic delete method , deletes data for the entities on the basis of condition.
        /// </summary>
        /// <param name="where"></param>
        /// <returns></returns>
        public void Delete(Func<T, Boolean> where)
        {
            try
            {
                IQueryable<T> objects = DbSet.Where<T>(where).AsQueryable();
                foreach (T obj in objects)
                    DbSet.Remove(obj);
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
            }
        }

        /// <summary>
        /// generic method to fetch all the records from db
        /// </summary>
        /// <returns></returns>
        //public virtual IEnumerable<T> GetAll()
        //{
        //    return DbSet.ToList();
        //}


        /// <summary>
        /// generic method to fetch all the records from db
        /// </summary>
        /// <returns></returns>
        public virtual IQueryable<T> GetAllByQuerable()
        {
            try
            {
                return DbSet.AsQueryable();
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;

            }
        }


        /// <summary>
        /// Inclue multiple
        /// </summary>
        /// <param name="predicate"></param>
        /// <param name="include"></param>
        /// <returns></returns>
        public IQueryable<T> GetWithInclude(
            System.Linq.Expressions.Expression<Func<T,
            bool>> predicate, params string[] include)
        {
            try
            {
                IQueryable<T> query = this.DbSet;
                query = include.Aggregate(query, (current, inc) => current.Include(inc));
                return query.Where(predicate);
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }
        }

        /// <summary>
        /// Generic method to check if entity exists
        /// </summary>
        /// <param name="primaryKey"></param>
        /// <returns></returns>
        public bool Exists(object primaryKey)
        {
            try
            {
                return DbSet.Find(primaryKey) != null;
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return false;
            }
        }


        /// <summary>
        /// Gets a single record by the specified criteria (usually the unique identifier)
        /// </summary>
        /// <param name="predicate">Criteria to match on</param>
        /// <returns>A single record that matches the specified criteria</returns>
        public T GetSingle(Func<T, bool> predicate)
        {
            try
            {
                return DbSet.Single<T>(predicate);
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }
        }

        /// <summary>
        /// The first record matching the specified criteria
        /// </summary>
        /// <param name="predicate">Criteria to match on</param>
        /// <returns>A single record containing the first record matching the specified criteria</returns>
        public T GetFirst(Func<T, bool> predicate)
        {
            try
            {
                return DbSet.First<T>(predicate);
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }
        }

        /// <summary>
        /// This method is used to Get all T set from Data Base
        /// </summary>
        /// <returns></returns>
        public IEnumerable<T> GetAll()
        {
            try
            {
                return DbSet.ToList();
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }
        }

        /// <summary>
        /// this method is used to Get all property of T set from Data Base
        /// </summary>
        /// <param name="property"></param>
        /// <returns></returns>
        public IEnumerable<T> GetAllByProperty(String property)
        {
            try
            {
                return DbSet.Include(property).ToList();
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }
        }

        /// <summary>
        /// This method is used to Get T set as per Primary key passed
        /// </summary>
        /// <param name="ModelId"></param>
        /// <returns></returns>
        public T GetById(long ModelId)
        {
            try
            {
                return DbSet.Find(ModelId);
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }
        }

        /// <summary>
        /// This method is used to Get T set as per Primary key passed
        /// </summary>
        /// <param name="ModelId"></param>
        /// <returns></returns>
        public T GetById(int ModelId)
        {
            try
            {
                return DbSet.Find(ModelId);
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }
        }

        /// <summary>
        /// This method is used to Get T model as per lambda Epression passed
        /// </summary>
        /// <param name="predicate">It holds lambda epression</param>
        /// <returns>It returns T model</returns>
        public T Get(Func<T, bool> predicate)
        {
            try
            {
                return DbSet.FirstOrDefault(predicate);
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }
        }

        /// <summary>
        /// This method is used to get property of T set from Data Base
        /// </summary>
        /// <param name="property"></param>
        /// <returns></returns>
        public T GetByProperty(String property)
        {
            try
            {
                return DbSet.Include(property).First();
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }
        }

        /// <summary>
        /// This method is used to Add T model inside The Data Base
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public T Add(T model)
        {
            try
            {
                DbSet.Add(model);
                return model;
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }
        }

        /// <summary>
        /// This method is used to Delete Model T as per primary key passed
        /// </summary>
        /// <param name="ModelId"></param>
        /// <returns></returns>
        public T Delete(T model)
        {
            try
            {
                DbSet.Remove(model);
                return model;
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }
        }

        /// <summary>
        /// this method is used to Update T Context in Data Base
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public T Update(T model)
        {
            try
            {
                DbSet.Attach(model);
                Context.Entry(model).State = EntityState.Modified;
                return model;
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }
        }

        /// <summary>
        /// Not working.
        /// this method is used to Update T Context in Data Base
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public T UpdateWithDeAttach(T model)
        {


            try
            {
                // detach
                //Context.Entry(model).State = EntityState.Detached;
                DbSet.Attach(model);
                Context.Entry(model).State = EntityState.Modified;
                return model;
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }
        }

        /// <summary>
        /// this method is used to Dispose the Data Context
        /// </summary>
        public void Dispose()
        {
            try
            {
                if (Context != null)
                    Context.Dispose();
            }
            catch (Exception ex)
            {
                _logger.Log(ex);

            }
        }

        /// <summary>
        /// This method is used to Get all set of <T> from Data Base
        /// </summary>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public IEnumerable<T> GetAll(Func<T, bool> predicate)
        {
            try
            {
                return DbSet.Where(predicate).ToList();
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }
        }

        /// <summary>
        /// This method is used to get Total nos of Element Present in T models
        /// </summary>
        /// <param name="predicate">It holds lambda expression for T model </param>
        /// <returns>Return Total Nos of Element</returns>
        public long Count(Func<T, bool> predicate)
        {
            try
            {
                return DbSet.LongCount(predicate);
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return 0;
            }
        }


        /// <summary>
        /// This method is used to Execute Stored Procedure as per Parameter Passed
        /// </summary>
        /// <typeparam name="P">It denote type of Response</typeparam>
        /// <param name="sqlStr">It holds Stored Procedure Name</param>
        /// <param name="param">It holds Stored Procedure Paramter(s)</param>
        /// <returns>Return P object </returns>
        internal P SPExecute<P>(string sqlStr, object[] param) where P : class
        {
            try
            {

                return Context.Set<P>().FromSqlRaw(sqlStr, param).ToList().SingleOrDefault();
                //var k =   _context.Set<P>().FromSqlRaw(sqlStr, param).ToList();
                //   return k[0];
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }
        }

        /// <summary>
        /// This method is used to Execute Stored Procedure as per Parameter Passed
        /// </summary>
        /// <typeparam name="P">It denote type of Response</typeparam>
        /// <param name="sqlStr">It holds Stored Procedure Name</param>
        /// <param name="param">It holds Stored Procedure Paramter(s)</param>
        /// <returns>Return list of P object </returns>
        internal IList<P> SPExecutes<P>(string sqlStr, object[] param) where P : class
        {
            try
            {
                return Context.Set<P>().FromSqlRaw(sqlStr, param).ToList();
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }

        }

        /// <summary>
        /// This method is used to Get affected rows number by calling a Stored Procedure
        /// </summary>
        /// <param name="sqlStr">It hold Stored procedure and Parameters's name</param>
        /// <param name="param">It hold parameters for stored procedure</param>
        /// <returns>It return affected rows number</returns>
        internal int SPExecuteByRow(string sqlStr, object[] param)
        {
            try
            {
                return Context.Database.ExecuteSqlRaw(sqlStr, param);
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return 0;
            }
        }

        /// <summary>
        /// This method is used to SaveAsync changes for a particular Model
        /// </summary>
        /// <returns></returns>
        public Task<int> SaveAsync()
        {
            try
            {
                return Context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.Log(ex);
                return null;
            }
        }
        /// <summary>
        /// Detaches the given entity from the context.
        /// </summary>
        /// <param name="entity">The entity to detach.</param>
        public void Detach(T entity)
        {
            var entry = Context.Entry(entity);
            if (entry.State != EntityState.Detached)
            {
                entry.State = EntityState.Detached;
            }
        }


        #endregion
    }
}

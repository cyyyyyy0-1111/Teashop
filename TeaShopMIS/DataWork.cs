using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;

namespace TeaShopMIS
{
    public class DataWork
    {
        // 获取连接字符串
        private static string connStr = ConfigurationManager.AppSettings["DBConn"];

        // 事务相关变量
        private static MySqlTransaction transaction;
        private static MySqlConnection transactionConn;

        // 1. 查询方法（返回DataTable）
        public static DataTable DataQuery(string sql)
        {
            if (transaction != null)
            {
                // 在事务中执行查询
                using (MySqlCommand cmd = new MySqlCommand(sql, transactionConn, transaction))
                {
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            else
            {
                // 非事务执行查询
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    try
                    {
                        conn.Open();
                        MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("数据库查询错误：" + ex.Message);
                    }
                }
            }
        }

        // 2. 执行方法（增删改）
        public static int DataExecute(string sql)
        {
            if (transaction != null)
            {
                // 在事务中执行
                using (MySqlCommand cmd = new MySqlCommand(sql, transactionConn, transaction))
                {
                    return cmd.ExecuteNonQuery();
                }
            }
            else
            {
                // 非事务执行
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    try
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand(sql, conn);
                        return cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("数据库操作错误：" + ex.Message);
                    }
                }
            }
        }

        // 3. 开始事务
        public static void BeginTransaction()
        {
            try
            {
                transactionConn = new MySqlConnection(connStr);
                transactionConn.Open();
                transaction = transactionConn.BeginTransaction();
            }
            catch (Exception ex)
            {
                throw new Exception("开始事务失败：" + ex.Message);
            }
        }

        // 4. 提交事务
        public static void CommitTransaction()
        {
            try
            {
                if (transaction != null)
                {
                    transaction.Commit();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("提交事务失败：" + ex.Message);
            }
            finally
            {
                CloseTransaction();
            }
        }

        // 5. 回滚事务
        public static void RollbackTransaction()
        {
            try
            {
                if (transaction != null)
                {
                    transaction.Rollback();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("回滚事务失败：" + ex.Message);
            }
            finally
            {
                CloseTransaction();
            }
        }

        // 6. 关闭事务连接
        private static void CloseTransaction()
        {
            try
            {
                if (transactionConn != null && transactionConn.State == ConnectionState.Open)
                {
                    transactionConn.Close();
                }
            }
            catch { /* 忽略关闭错误 */ }
            finally
            {
                transaction = null;
                transactionConn = null;
            }
        }

        // 7. 执行标量查询
        public static object ExecuteScalar(string sql)
        {
            if (transaction != null)
            {
                // 在事务中执行
                using (MySqlCommand cmd = new MySqlCommand(sql, transactionConn, transaction))
                {
                    return cmd.ExecuteScalar();
                }
            }
            else
            {
                // 非事务执行
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    try
                    {
                        conn.Open();
                        MySqlCommand cmd = new MySqlCommand(sql, conn);
                        return cmd.ExecuteScalar();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("数据库操作错误：" + ex.Message);
                    }
                }
            }
        }

        // 8. 安全过滤字符串
        public static string StringFilter(string str)
        {
            if (string.IsNullOrEmpty(str)) return str;

            // 替换单引号
            str = str.Replace("'", "''");

            // 防止SQL注入
            str = str.Replace("--", "");
            str = str.Replace(";", "");
            str = str.Replace("/*", "");
            str = str.Replace("*/", "");

            // 去掉首尾空格
            str = str.Trim();

            return str;
        }

        // 9. 检查数据库连接
        public static bool TestConnection()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        // 10. 获取连接字符串（用于调试）
        public static string GetConnectionString()
        {
            return connStr;
        }
    }
}
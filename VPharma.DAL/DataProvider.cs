// Lớp truy cập dữ liệu DataProvider
// Chức năng:
// - Là lớp duy nhất mở kết nối và chạy lệnh SQL tới cơ sở dữ liệu VPharmaDB.
// - Đọc chuỗi kết nối "VPharmaConn" trong App.config của tầng giao diện.
// - Chạy SELECT, INSERT/UPDATE/DELETE, lệnh trả một giá trị và nhóm lệnh trong một giao dịch.

using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace VPharma.DAL
{
    // Lớp truy cập dữ liệu dùng chung (singleton) của tầng dữ liệu, mọi lớp DAL gọi qua DataProvider.Instance.
    public class DataProvider
    {
        private const string ConnectionName = "VPharmaConn";

        private static readonly object _lock = new object();
        private static DataProvider _instance;

        // Lấy thể hiện duy nhất của lớp truy cập dữ liệu.
        public static DataProvider Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new DataProvider();
                    }
                    return _instance;
                }
            }
        }

        // Chặn tạo đối tượng từ bên ngoài để giữ đúng một thể hiện.
        private DataProvider()
        {
        }

        // Chạy câu SELECT, trả về bảng kết quả.
        public DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = CreateConnection())
            {
                conn.Open();
                return ExecuteQuery(conn, null, sql, parameters);
            }
        }

        // Chạy câu SELECT trên kết nối và giao dịch có sẵn, trả về bảng kết quả.
        public DataTable ExecuteQuery(SqlConnection conn, SqlTransaction tran, string sql, params SqlParameter[] parameters)
        {
            using (var cmd = CreateCommand(conn, tran, sql, parameters))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                var dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // Chạy INSERT, UPDATE, DELETE, trả về số dòng bị tác động.
        public int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (var conn = CreateConnection())
            {
                conn.Open();
                return ExecuteNonQuery(conn, null, sql, parameters);
            }
        }

        // Chạy INSERT, UPDATE, DELETE trên kết nối và giao dịch có sẵn, trả về số dòng bị tác động.
        public int ExecuteNonQuery(SqlConnection conn, SqlTransaction tran, string sql, params SqlParameter[] parameters)
        {
            using (var cmd = CreateCommand(conn, tran, sql, parameters))
            {
                return cmd.ExecuteNonQuery();
            }
        }

        // Chạy câu trả về một giá trị đơn, ví dụ COUNT(*) hoặc SCOPE_IDENTITY().
        public object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (var conn = CreateConnection())
            {
                conn.Open();
                return ExecuteScalar(conn, null, sql, parameters);
            }
        }

        // Chạy câu trả về một giá trị đơn trên kết nối và giao dịch có sẵn.
        public object ExecuteScalar(SqlConnection conn, SqlTransaction tran, string sql, params SqlParameter[] parameters)
        {
            using (var cmd = CreateCommand(conn, tran, sql, parameters))
            {
                return cmd.ExecuteScalar();
            }
        }

        // Chạy nhiều lệnh trong một giao dịch; lỗi ở bất kỳ lệnh nào thì hoàn tác toàn bộ.
        public void ExecuteTransaction(Action<SqlConnection, SqlTransaction> work)
        {
            if (work == null) throw new ArgumentNullException("work");

            using (var conn = CreateConnection())
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        work(conn, tran);
                        tran.Commit();
                    }
                    catch (Exception)
                    {
                        // Hoàn tác toàn bộ giao dịch rồi ném lại lỗi gốc cho tầng nghiệp vụ xử lý.
                        RollbackQuietly(tran);
                        throw;
                    }
                }
            }
        }

        // Tạo kết nối mới từ chuỗi kết nối trong App.config.
        private static SqlConnection CreateConnection()
        {
            return new SqlConnection(GetConnectionString());
        }

        // Đọc chuỗi kết nối "VPharmaConn"; báo lỗi rõ ràng nếu App.config chưa khai báo.
        private static string GetConnectionString()
        {
            var setting = ConfigurationManager.ConnectionStrings[ConnectionName];
            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
            {
                throw new InvalidOperationException(
                    "Không tìm thấy chuỗi kết nối '" + ConnectionName + "' trong App.config.");
            }
            return setting.ConnectionString;
        }

        // Tạo lệnh SQL gắn kết nối, giao dịch và danh sách tham số.
        private static SqlCommand CreateCommand(SqlConnection conn, SqlTransaction tran, string sql, SqlParameter[] parameters)
        {
            if (conn == null) throw new ArgumentNullException("conn");

            var cmd = new SqlCommand(sql, conn);
            cmd.CommandType = CommandType.Text;
            if (tran != null) cmd.Transaction = tran;

            if (parameters != null)
            {
                foreach (var p in parameters)
                {
                    if (p == null) continue;

                    // Ràng buộc dữ liệu: giá trị null được truyền xuống SQL Server dưới dạng DBNull.Value.
                    if (p.Value == null) p.Value = DBNull.Value;
                    cmd.Parameters.Add(p);
                }
            }
            return cmd;
        }

        // Hoàn tác giao dịch, bỏ qua lỗi khi hoàn tác để không che mất lỗi gốc.
        private static void RollbackQuietly(SqlTransaction tran)
        {
            try
            {
                tran.Rollback();
            }
            catch (Exception)
            {
                // Kết nối có thể đã đóng; lỗi gốc vẫn được ném lại ở nơi gọi.
            }
        }
    }
}

#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace log4net {
public unsafe interface ILog {
	public abstract global::System.Boolean get_IsDebugEnabled();
	public abstract global::System.Boolean get_IsInfoEnabled();
	public abstract global::System.Boolean get_IsWarnEnabled();
	public abstract global::System.Boolean get_IsErrorEnabled();
	public abstract global::System.Boolean get_IsFatalEnabled();
	public abstract void Debug(global::System.Object message);
	public abstract void Debug(global::System.Object message, global::System.Exception exception);
	public abstract void DebugFormat(global::System.String format, global::System.Object[] args);
	public abstract void Info(global::System.Object message);
	public abstract void Info(global::System.Object message, global::System.Exception exception);
	public abstract void InfoFormat(global::System.String format, global::System.Object[] args);
	public abstract void Warn(global::System.Object message);
	public abstract void Warn(global::System.Object message, global::System.Exception exception);
	public abstract void WarnFormat(global::System.String format, global::System.Object[] args);
	public abstract void Error(global::System.Object message);
	public abstract void Error(global::System.Object message, global::System.Exception exception);
	public abstract void ErrorFormat(global::System.String format, global::System.Object[] args);
	public abstract void Fatal(global::System.Object message);
	public abstract void Fatal(global::System.Object message, global::System.Exception exception);
	public abstract void FatalFormat(global::System.String format, global::System.Object[] args);
}
}

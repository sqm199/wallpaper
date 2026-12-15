namespace Lively.Commandline
{
    public interface ICommandHandler
    {
        /// <summary>
        /// 解析命令行参数。
        /// </summary>
        /// <param name="args"></param>
        void ParseArgs(string[] args);
    }
}
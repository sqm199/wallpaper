using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;

namespace Lively.Common.Helpers.MVVM
{
    //参考：https://rachel53461.wordpress.com/2011/05/08/simplemvvmexample/
    [Obsolete("Use CommunityToolkit source generator instead.")]
    public abstract class ObservableObject : INotifyPropertyChanged
    {
        #region INotifyPropertyChanged Members

        /// <summary>
        /// 当此对象上的属性具有新值时引发。
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// 引发此对象的 PropertyChanged 事件。
        /// </summary>
        /// <param name="propertyName">具有新值的属性。</param>
        protected virtual void OnPropertyChanged([CallerMemberName]string propertyName = "")
        {
            this.VerifyPropertyName(propertyName);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion // INotifyPropertyChanged Members

        #region Debugging Aides

        /// <summary>
        /// 如果此对象没有具有指定名称的
        /// 公共属性，则警告开发者。此
        /// 方法在 Release 构建中不存在。
        /// </summary>
        [Conditional("DEBUG")]
        [DebuggerStepThrough]
        public virtual void VerifyPropertyName(string propertyName)
        {
            // 验证属性名与此对象上真实的、
            // 公共实例属性匹配。
            if (TypeDescriptor.GetProperties(this)[propertyName] == null)
            {
                string msg = "Invalid property name: " + propertyName;

                if (this.ThrowOnInvalidPropertyName)
                    throw new Exception(msg);
                else
                    Debug.Fail(msg);
            }
        }

        /// <summary>
        /// 返回当向 VerifyPropertyName 方法传递无效属性名时，
        /// 是引发异常还是使用 Debug.Fail()。
        /// 默认值为 false，但单元测试使用的子类可能会
        /// 重写此属性的 getter 以返回 true。
        /// </summary>
        protected virtual bool ThrowOnInvalidPropertyName { get; private set; }

        #endregion // Debugging Aides
    }
}

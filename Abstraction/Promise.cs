//using System;
//using System.Threading.Tasks;

//namespace Blazorify.JavaScript.Abstraction {
//	public interface Promise<T> {
//		#region Methods

//		Task<T> then(Action<T> onFulfilled, Action<Exception> onRejected = null);
//		Promise<T> @catch(Action<Exception> onRejected);
//        Promise<U> then<U>(Func<T, U> onFulfilled, Func<Exception, U> onRejected = null);
//		Promise<U> @finally<U>(Action onFinally);

//        #endregion

//        #region Events

//        // Promise<T> does not have specific events.

//        #endregion
//    }
//}

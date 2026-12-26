using Dualverse.Properties;
using System.Collections.Generic;

namespace Dualverse
{
	internal class ServiceList
	{
		private List<Service> serviceList = new List<Service>();

		public ServiceList() {
			serviceList.Add(new Service(Resources.ServiceX, "https://twitter.com/"));
			serviceList.Add(new Service(Resources.ServiceXPro, "https://pro.twitter.com/"));
			serviceList.Add(new Service("Bluesky", "https://bsky.app/"));
			serviceList.Add(new Service("Threads", "https://threads.net/"));
			serviceList.Add(new Service("Misskey.io", "https://misskey.io/"));
			serviceList.Add(new Service("mstdn.jp", "https://mstdn.jp/"));
			serviceList.Add(new Service("Pawoo", "https://pawoo.net/"));
			serviceList.Add(new Service("fedibird", "https://fedibird.com/"));
			serviceList.Add(new Service(Resources.ServiceCustom, ""));
		}

		public int Count() {
			return serviceList.Count;
		}

		public Service Get(int index) {
			return serviceList[index];
		}
	}
}

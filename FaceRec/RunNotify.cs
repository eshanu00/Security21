using DataLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FaceRec
{
    public class RunNotify
    {
        private readonly NotifyAth _alertService;

        public RunNotify(NotifyAth alertService) {
            _alertService = alertService;
        }

        public async Task Run(DateTime time) {
            await _alertService.SendAlertAsync($"Security Breach On: {time.ToString("yy:MM:dd - HH:mm:ss")}");
        }
    }
}

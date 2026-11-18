using System;
using System.Collections.Generic;
using KI_HLADAS.Models;
using KI_HLADAS.Repositories;

namespace KI_HLADAS.Services
{
    /// <summary>
    /// 검사 결과 DB 저장 + 서버 전송
    /// </summary>
    public class ResultService
    {
        private readonly HltResultRepository _hltRepo;
        private readonly AdasResultRepository _adasRepo;
        private readonly ClientSocket _clientSocket;

        public ResultService(HltResultRepository hltRepo,
            AdasResultRepository adasRepo, ClientSocket clientSocket)
        {
            _hltRepo = hltRepo;
            _adasRepo = adasRepo;
            _clientSocket = clientSocket;
        }

        public string SaveHltResult(HltResult result)
        {
            if (string.IsNullOrEmpty(result.TestNo))
                result.TestNo = _hltRepo.GetNextTestNo();
            result.TestDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            _hltRepo.Insert(result);
            return result.TestNo;
        }

        public void SaveAdasResult(AdasResult result)
        {
            if (string.IsNullOrEmpty(result.TestNo))
                result.TestNo = _hltRepo.GetNextTestNo();
            result.TestDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            _adasRepo.Insert(result);
        }

        public bool SendHltToServer(HltResult result, string beamType)
        {
            if (_clientSocket == null || !_clientSocket.IsConnected())
                return false;
            _clientSocket.SendResult(result, beamType);
            return true;
        }

        /// <summary>HLT 결과 저장 + 서버 전송 (전송 실패 시 false 반환, DB 저장은 유지)</summary>
        public (string testNo, bool sendOk) SaveAndSendHlt(HltResult result, bool highMeasured, bool lowMeasured)
        {
            string testNo = SaveHltResult(result);
            try
            {
                if (highMeasured) SendHltToServer(result, "HIGH");
                if (lowMeasured) SendHltToServer(result, "LOW");
                return (testNo, true);
            }
            catch
            {
                return (testNo, false);
            }
        }

        public List<HltResult> GetByDateRange(DateTime start, DateTime end)
        {
            return _hltRepo.GetByDateRange(start, end);
        }

        public HltResult GetLatestByVin(string vin)
        {
            return _hltRepo.GetLatestByVin(vin);
        }

        public HltResult GetLatest()
        {
            return _hltRepo.GetLatest();
        }

        public int ResendToServer(string vin)
        {
            var result = _hltRepo.GetLatestByVin(vin);
            if (result == null) return 0;

            int sent = 0;
            if (SendHltToServer(result, "HIGH")) sent++;
            if (SendHltToServer(result, "LOW")) sent++;
            return sent;
        }
    }
}

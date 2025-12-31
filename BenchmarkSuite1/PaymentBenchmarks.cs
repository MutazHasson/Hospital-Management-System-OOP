using BenchmarkDotNet.Attributes;
using System;
using System.IO;
using Session_8.Classes;
using Microsoft.VSDiagnostics;

namespace Session_8.Benchmarks
{
    [CPUUsageDiagnoser]
    public class PaymentBenchmarks
    {
        private CashPaymentServices _cash;
        private VisaPayment _visa;
        private TextWriter _originalOut;
        [GlobalSetup]
        public void Setup()
        {
            _originalOut = Console.Out;
            Console.SetOut(TextWriter.Null); // suppress console during benchmark
            _cash = new CashPaymentServices();
            _visa = new VisaPayment();
        }

        [GlobalCleanup]
        public void Cleanup()
        {
            Console.SetOut(_originalOut);
        }

        [Benchmark]
        public void Cash_Pay() => _cash.Pay(100m);
        [Benchmark]
        public void Visa_Pay_Valid() => _visa.Pay(100m);
        [Benchmark]
        public void Visa_Pay_Invalid()
        {
            try
            {
                _visa.Pay(5m);
            }
            catch
            {
            }
        }
    }
}
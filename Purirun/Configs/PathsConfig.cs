// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text;

namespace Purirun.Configs
{
    public static class PathsConfig
    {
        public static string ConfigPath => Environment.GetEnvironmentVariable("MEN_MEN_CONFIG_DATA_PATH") ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "MenMen");
        public static string ConfigFilePath => Path.Combine(ConfigPath, "config.json");
        public static string DefaultDataPath => Path.Combine(ConfigPath, "data");
        public static string DefaultOnnxPath => Path.Combine(ConfigPath, "onnx");
        public static string DefaultTorchPath => Path.Combine(ConfigPath, "torch");
        public static string DataPath => Environment.GetEnvironmentVariable("MEN_MEN_DATA_PATH") ?? DefaultDataPath;
        public static string OnnxPath => Environment.GetEnvironmentVariable("MEN_MEN_ONNX_PATH") ?? DefaultOnnxPath;
        public static string TorchPath => Environment.GetEnvironmentVariable("MEN_MEN_TORCH_PATH") ?? DefaultTorchPath;

        public static string DataFilePath => Path.Combine(DataPath, "data.jsonl");
        public static string OnnxFilePath => Path.Combine(OnnxPath, "model.onnx");
        public static string TorchFilePath => Path.Combine(TorchPath, "model.pth");
    }
}

using System.IO;
using UnityEditor;
using UnityEngine;

namespace GS.Unity.EditorTools
{
    public sealed class AudioImportRules : AssetPostprocessor
    {
        private const string Root = "Assets/Resources/Audio/";
        private const float LongSeconds = 3f;
        private const float Quality = 0.6f;

        public override uint GetVersion() => 1;

        private void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(Root, System.StringComparison.Ordinal))
            {
                return;
            }

            var importer = (AudioImporter)assetImporter;
            bool isMusic = assetPath.StartsWith(Root + "Musik/", System.StringComparison.Ordinal);
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            settings.preloadAudioData = !isMusic;
            settings.quality = Quality;
            Choose(ref settings, isMusic);
            importer.loadInBackground = isMusic;
            importer.defaultSampleSettings = settings;
        }

        private void Choose(ref AudioImporterSampleSettings settings, bool isMusic)
        {
            bool isWave = Path.GetExtension(assetPath) == ".wav";
            bool isInterface = assetPath.StartsWith(Root + "Efek/Antarmuka/", System.StringComparison.Ordinal);
            if (isMusic)
            {
                settings.loadType = AudioClipLoadType.Streaming;
                settings.compressionFormat = AudioCompressionFormat.Vorbis;
                return;
            }

            if (isInterface || (isWave && new FileInfo(assetPath).Length < LongSeconds * 48000 * 4))
            {
                settings.loadType = AudioClipLoadType.DecompressOnLoad;
                settings.compressionFormat = isInterface ? AudioCompressionFormat.PCM : AudioCompressionFormat.ADPCM;
                return;
            }

            settings.loadType = AudioClipLoadType.CompressedInMemory;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
        }
    }
}

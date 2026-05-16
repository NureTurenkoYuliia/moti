import { useEffect, useState } from "react";
import {
  getAllLprs,
  generateResult,
  getAllResults,
  getAlternativeById,
} from "../api/api";
import "../styles/results.css";

const ResultsPage = () => {
  const [lprs, setLprs] = useState<any[]>([]);
  const [results, setResults] = useState<any[]>([]);
  const [lprId, setLprId] = useState(0);
  const [alternativeNames, setAlternativeNames] = useState<
    Record<number, string>
  >({});

  useEffect(() => {
    loadData();
  }, []);

  const loadAlternativeNames = async (resultsData: any[]) => {
    const uniqueAlternativeIds = [
      ...new Set(resultsData.map((x) => x.alternativeId)),
    ];

    const alternativeMap: Record<number, string> = {};

    for (const id of uniqueAlternativeIds) {
      const response = await getAlternativeById(id);
      alternativeMap[id] = response.data.name;
    }

    setAlternativeNames(alternativeMap);
  };

  const loadData = async () => {
    const lprsResponse = await getAllLprs();
    const resultsResponse = await getAllResults();
    const resultsData = resultsResponse.data;

    setLprs(lprsResponse.data);
    setResults(resultsData);

    await loadAlternativeNames(resultsData);
  };

  const handleGenerate = async () => {
    await generateResult({ lprId });
    loadData();
  };

  return (
    <div className="results-container">
      <div className="results-card">
        <h2>Generate Results</h2>

        <select
          value={lprId}
          onChange={(e) => setLprId(Number(e.target.value))}
        >
          <option value={0}>Select LPR</option>
          {lprs.map((item) => (
            <option key={item.id} value={item.id}>
              {item.name}
            </option>
          ))}
        </select>

        <button onClick={handleGenerate}>Generate Ranking</button>

        <table>
          <thead>
            <tr>
              <th>Alternative ID</th>
              <th>Score</th>
              <th>Rank</th>
            </tr>
          </thead>

          <tbody>
            {results.map((item) => (
              <tr key={item.id}>
                <td>
                  {alternativeNames[item.alternativeId] || item.alternativeId}
                </td>
                <td>{item.score}</td>
                <td>{item.rank}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
};

export default ResultsPage;

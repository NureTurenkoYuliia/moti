import { BrowserRouter, Navigate, Route, Routes } from "react-router-dom";
import Navbar from "./components/Navbar";
import ManagementPage from "./pages/ManagementPage";
import LprRegistrationPage from "./pages/LprRegistrationPage";
import EvaluationPage from "./pages/EvaluationPage";
import ResultsPage from "./pages/ResultsPage";
import PairwiseDecisionPage from "./pages/PairwiseDecisionPage";
import CollectiveDecisionPage from "./pages/CollectiveDecisionPage";

function App() {
  return (
    <BrowserRouter>
      <Navbar />
      <Routes>
        <Route path="/" element={<Navigate to="/management" replace />} />

        <Route path="/management" element={<ManagementPage />} />

        <Route path="/lpr-registration" element={<LprRegistrationPage />} />

        <Route path="/evaluation" element={<EvaluationPage />} />

        <Route path="/results" element={<ResultsPage />} />
      
        <Route path="/pairwise-decision" element={<PairwiseDecisionPage />} />
        
        <Route path="/collective-decision" element={<CollectiveDecisionPage />} />
      </Routes>
    </BrowserRouter>
  );
}

export default App;
